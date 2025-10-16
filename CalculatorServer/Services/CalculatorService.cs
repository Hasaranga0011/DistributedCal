using DistCalc.Protos;
using Grpc.Core;
using Shared;

namespace CalculatorServer.Services
{
    public class CalculatorService : Calculator.CalculatorBase
    {
        private readonly VectorClock _vectorClock;
        private readonly ConnectionLimiter _connectionLimiter;
        private readonly TransactionManager _transactionManager;
        private readonly GossipService _gossipService;
        private readonly LoadBalancerMetrics _loadMetrics;
        private readonly Random _rnd = new();

        public CalculatorService(VectorClock vc, ConnectionLimiter connectionLimiter, 
                                TransactionManager transactionManager, GossipService gossipService,
                                LoadBalancerMetrics loadMetrics)
        {
            _vectorClock = vc;
            _connectionLimiter = connectionLimiter;
            _transactionManager = transactionManager;
            _gossipService = gossipService;
            _loadMetrics = loadMetrics;
        }

        private bool SimulateError(double number)
        {
            if (number < 0) return true;
            return _rnd.Next(10) == 0;
        }

        private string GetClientId(ServerCallContext context)
        {
            var peer = context.Peer ?? "Unknown";
            return peer.Replace("ipv6:[::ffff:", "").Replace("ipv4:", "").Replace("]", "");
        }

        private async Task<CalculationResponse> CheckConnectionAndExecute<T>(
            T request, 
            ServerCallContext context, 
            Func<T, Task<CalculationResponse>> operation) where T : class
        {
            var clientId = GetClientId(context);
            
            if (!_connectionLimiter.TryAcquireConnection(clientId))
            {
                return new CalculationResponse
                {
                    IsSuccess = false,
                    ErrorMessage = $"Server busy. Only one client allowed at a time. Current client: {_connectionLimiter.GetActiveClient()}",
                    VectorClock = { _vectorClock.ToDictionary() }
                };
            }

            try
            {
                _loadMetrics.IncrementConnections();
                _connectionLimiter.UpdateActivity(clientId);
                
                var result = await operation(request);
                
                return result;
            }
            catch (Exception ex)
            {
                return new CalculationResponse
                {
                    IsSuccess = false,
                    ErrorMessage = $"Server error: {ex.Message}",
                    VectorClock = { _vectorClock.ToDictionary() }
                };
            }
            finally
            {
                _loadMetrics.DecrementConnections();
            }
        }

        public override async Task<CalculationResponse> Square(CalculationRequest req, ServerCallContext context)
        {
            return await CheckConnectionAndExecute(req, context, async (request) =>
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Processing Square operation for {request.Number}");
                
                _vectorClock.Merge(request.VectorClock);
                _vectorClock.Tick();
                var before = _vectorClock.Clone();

                await Task.Delay(2000 + _rnd.Next(1000));

                if (SimulateError(request.Number))
                {
                    _vectorClock.Rollback(before);
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Square operation failed (simulated)");
                    return new CalculationResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "Operation failed (simulated).",
                        VectorClock = { _vectorClock.ToDictionary() }
                    };
                }

                var res = request.Number * request.Number;
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Square operation successful: {request.Number}² = {res}");

                return new CalculationResponse
                {
                    Result = res,
                    IsSuccess = true,
                    VectorClock = { _vectorClock.ToDictionary() }
                };
            });
        }

        public override async Task<CalculationResponse> Cube(CalculationRequest req, ServerCallContext context)
        {
            return await CheckConnectionAndExecute(req, context, async (request) =>
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Processing Cube operation for {request.Number}");
                
                _vectorClock.Merge(request.VectorClock);
                _vectorClock.Tick();
                var before = _vectorClock.Clone();

                await Task.Delay(2000 + _rnd.Next(1000));

                if (SimulateError(request.Number))
                {
                    _vectorClock.Rollback(before);
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Cube operation failed (simulated)");
                    return new CalculationResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "Operation failed (simulated).",
                        VectorClock = { _vectorClock.ToDictionary() }
                    };
                }

                var res = request.Number * request.Number * request.Number;
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Cube operation successful: {request.Number}³ = {res}");
                
                return new CalculationResponse
                {
                    Result = res,
                    IsSuccess = true,
                    VectorClock = { _vectorClock.ToDictionary() }
                };
            });
        }

        public override async Task<CalculationResponse> SlowMultiply(MultiplyRequest req, ServerCallContext context)
        {
            return await CheckConnectionAndExecute(req, context, async (request) =>
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Processing SlowMultiply operation for {request.A} × {request.B}");
                
                _vectorClock.Merge(request.VectorClock);
                _vectorClock.Tick();
                var before = _vectorClock.Clone();

                await Task.Delay(3000);

                if (SimulateError(request.A + request.B))
                {
                    _vectorClock.Rollback(before);
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] SlowMultiply operation failed (simulated)");
                    return new CalculationResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "Operation failed (simulated).",
                        VectorClock = { _vectorClock.ToDictionary() }
                    };
                }

                var res = request.A * request.B;
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] SlowMultiply operation successful: {request.A} × {request.B} = {res}");
                
                return new CalculationResponse
                {
                    Result = res,
                    IsSuccess = true,
                    VectorClock = { _vectorClock.ToDictionary() }
                };
            });
        }

        // Two-Phase Commit Implementation
        public override Task<PrepareResponse> Prepare(TransactionRequest request, ServerCallContext context)
        {
            Console.WriteLine($"[TwoPC] Received PREPARE for transaction {request.TransactionId}");
            
            _vectorClock.Merge(request.VectorClock);
            _vectorClock.Tick();

            var canCommit = !SimulateError(request.Number);
            
            if (_transactionManager.Prepare(request.TransactionId, request.OperationType, 
                                           request.Number, request.SecondNumber, 
                                           request.VectorClock.ToDictionary()))
            {
                return Task.FromResult(new PrepareResponse
                {
                    TransactionId = request.TransactionId,
                    CanCommit = canCommit,
                    ErrorMessage = canCommit ? "" : "Simulated failure during prepare",
                    VectorClock = { _vectorClock.ToDictionary() }
                });
            }

            return Task.FromResult(new PrepareResponse
            {
                TransactionId = request.TransactionId,
                CanCommit = false,
                ErrorMessage = "Transaction already exists",
                VectorClock = { _vectorClock.ToDictionary() }
            });
        }

        public override async Task<CommitResponse> Commit(CommitRequest request, ServerCallContext context)
        {
            Console.WriteLine($"[TwoPC] Received COMMIT for transaction {request.TransactionId}");
            
            var txState = _transactionManager.GetTransaction(request.TransactionId);
            if (txState == null)
            {
                return new CommitResponse
                {
                    TransactionId = request.TransactionId,
                    Committed = false,
                    VectorClock = { _vectorClock.ToDictionary() }
                };
            }

            double result = 0;
            switch (txState.OperationType.ToLower())
            {
                case "square":
                    result = txState.Number * txState.Number;
                    break;
                case "cube":
                    result = txState.Number * txState.Number * txState.Number;
                    break;
                case "multiply":
                    result = txState.Number * txState.SecondNumber;
                    break;
            }

            await Task.Delay(1000);

            if (_transactionManager.Commit(request.TransactionId, result, out var state))
            {
                _vectorClock.Tick();
                return new CommitResponse
                {
                    TransactionId = request.TransactionId,
                    Committed = true,
                    Result = result,
                    VectorClock = { _vectorClock.ToDictionary() }
                };
            }

            return new CommitResponse
            {
                TransactionId = request.TransactionId,
                Committed = false,
                VectorClock = { _vectorClock.ToDictionary() }
            };
        }

        public override Task<AbortResponse> Abort(AbortRequest request, ServerCallContext context)
        {
            Console.WriteLine($"[TwoPC] Received ABORT for transaction {request.TransactionId}");
            
            var aborted = _transactionManager.Abort(request.TransactionId);
            
            if (aborted)
            {
                var txState = _transactionManager.GetTransaction(request.TransactionId);
                if (txState != null)
                {
                    _vectorClock.Merge(txState.VectorClock);
                }
            }

            return Task.FromResult(new AbortResponse
            {
                TransactionId = request.TransactionId,
                Aborted = aborted
            });
        }

        // Gossip Protocol Implementation
        public override Task<GossipResponse> GossipSync(GossipRequest request, ServerCallContext context)
        {
            Console.WriteLine($"[Gossip] Received gossip from {request.ServerId}");
            
            var updated = _gossipService.ReceiveGossip(request.ServerId, request.VectorClock.ToDictionary());
            
            return Task.FromResult(new GossipResponse
            {
                ServerId = _vectorClock.ToString(),
                VectorClock = { _vectorClock.ToDictionary() },
                Updated = updated
            });
        }

        // Load Balancing Implementation
        public override Task<HealthCheckResponse> HealthCheck(HealthCheckRequest request, ServerCallContext context)
        {
            var metrics = _loadMetrics.GetMetrics();
            
            Console.WriteLine($"[LoadBalancer] Health check from {request.ClientId} - Active: {metrics.ActiveConnections}");
            
            return Task.FromResult(new HealthCheckResponse
            {
                ServerId = metrics.NodeId,
                IsHealthy = metrics.IsHealthy,
                ActiveConnections = metrics.ActiveConnections,
                TotalRequests = metrics.TotalRequests,
                AverageResponseTime = metrics.AverageResponseTime
            });
        }
    }
}
