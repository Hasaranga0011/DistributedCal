using CalculatorServer.Services;
using CalculatorServer.Models;
using Shared;

var tasks = new List<Task>();

tasks.Add(CreateServer("5101", "S1"));
//tasks.Add(CreateServer("5102", "S2"));
tasks.Add(CreateServer("5103", "S3"));

Console.WriteLine("Starting three Calculator servers on ports 5101, 5102, and 5103...");
Console.WriteLine("Features: Two-Phase Commit, Gossip Protocol, Load Balancing, REST API");
await Task.WhenAll(tasks);

static Task CreateServer(string port, string nodeId)
{
    return Task.Run(async () =>
    {
        var builder = WebApplication.CreateBuilder();

        builder.WebHost.UseUrls($"http://localhost:{port}");

        // CORS for React frontend
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowReact", policy =>
            {
                policy.WithOrigins("http://localhost:3000")
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        var vectorClock = new VectorClock(nodeId);
        builder.Services.AddSingleton(vectorClock);

        builder.Services.AddSingleton<ConnectionLimiter>();
        builder.Services.AddSingleton<TransactionManager>();

        var gossipService = new GossipService(vectorClock, nodeId);
        builder.Services.AddSingleton(gossipService);

        var loadMetrics = new LoadBalancerMetrics(nodeId);
        builder.Services.AddSingleton(loadMetrics);

        builder.Services.AddGrpc();

        var app = builder.Build();

        app.UseCors("AllowReact");

        if (nodeId == "S1")
        {
            gossipService.RegisterServer("S2", "http://localhost:5102");
            gossipService.RegisterServer("S3", "http://localhost:5103");
        }
        else if (nodeId == "S2")
        {
            gossipService.RegisterServer("S1", "http://localhost:5101");
            gossipService.RegisterServer("S3", "http://localhost:5103");
        }
        else if (nodeId == "S3")
        {
            gossipService.RegisterServer("S1", "http://localhost:5101");
            gossipService.RegisterServer("S2", "http://localhost:5102");
        }

        gossipService.StartGossiping();

        app.MapGrpcService<CalculatorService>();
        app.MapGet("/", () => $"Server {nodeId} on port {port} - REST API Enabled");

        var rnd = new Random();

        // Health Check
        app.MapGet("/api/health", (LoadBalancerMetrics metrics) =>
        {
            var m = metrics.GetMetrics();
            return new HealthCheckResponseDto
            {
                ServerId = m.NodeId,
                IsHealthy = m.IsHealthy,
                ActiveConnections = m.ActiveConnections,
                TotalRequests = m.TotalRequests,
                AverageResponseTime = m.AverageResponseTime
            };
        });

        // Square
        app.MapPost("/api/calc/square", async (
            HttpContext ctx,
            CalculationRequestDto dto,
            VectorClock vc,
            ConnectionLimiter limiter,
            LoadBalancerMetrics metrics) =>
        {
            string clientId = $"{ctx.Connection.RemoteIpAddress}:{ctx.Connection.RemotePort}";

            if (!limiter.TryAcquireConnection(clientId))
            {
                return Results.Json(new CalculationResponseDto
                {
                    IsSuccess = false,
                    ErrorMessage = "Server busy",
                    VectorClock = new Dictionary<string, int>(vc.ToDictionary())
                });
            }

            try
            {
                metrics.IncrementConnections();
                vc.Merge(dto.VectorClock);
                vc.Tick();
                var before = vc.Clone();

                await Task.Delay(2000 + rnd.Next(1000));

                if (dto.Number < 0 || rnd.Next(10) == 0)
                {
                    vc.Rollback(before);
                    return Results.Json(new CalculationResponseDto
                    {
                        IsSuccess = false,
                        ErrorMessage = "Operation failed (simulated).",
                        VectorClock = new Dictionary<string, int>(vc.ToDictionary())
                    });
                }

                var res = dto.Number * dto.Number;
                return Results.Json(new CalculationResponseDto
                {
                    Result = res,
                    IsSuccess = true,
                    VectorClock = new Dictionary<string, int>(vc.ToDictionary())
                });
            }
            finally
            {
                metrics.DecrementConnections();
                limiter.UpdateActivity(clientId);
            }
        });

        // Cube
        app.MapPost("/api/calc/cube", async (
            HttpContext ctx,
            CalculationRequestDto dto,
            VectorClock vc,
            ConnectionLimiter limiter,
            LoadBalancerMetrics metrics) =>
        {
            string clientId = $"{ctx.Connection.RemoteIpAddress}:{ctx.Connection.RemotePort}";

            if (!limiter.TryAcquireConnection(clientId))
            {
                return Results.Json(new CalculationResponseDto
                {
                    IsSuccess = false,
                    ErrorMessage = "Server busy",
                    VectorClock = new Dictionary<string, int>(vc.ToDictionary())
                });
            }

            try
            {
                metrics.IncrementConnections();
                vc.Merge(dto.VectorClock);
                vc.Tick();
                var before = vc.Clone();

                await Task.Delay(2000 + rnd.Next(1000));

                if (dto.Number < 0 || rnd.Next(10) == 0)
                {
                    vc.Rollback(before);
                    return Results.Json(new CalculationResponseDto
                    {
                        IsSuccess = false,
                        ErrorMessage = "Operation failed (simulated).",
                        VectorClock = new Dictionary<string, int>(vc.ToDictionary())
                    });
                }

                var res = dto.Number * dto.Number * dto.Number;
                return Results.Json(new CalculationResponseDto
                {
                    Result = res,
                    IsSuccess = true,
                    VectorClock = new Dictionary<string, int>(vc.ToDictionary())
                });
            }
            finally
            {
                metrics.DecrementConnections();
                limiter.UpdateActivity(clientId);
            }
        });

        // Multiply
        app.MapPost("/api/calc/multiply", async (
            HttpContext ctx,
            MultiplyRequestDto dto,
            VectorClock vc,
            ConnectionLimiter limiter,
            LoadBalancerMetrics metrics) =>
        {
            string clientId = $"{ctx.Connection.RemoteIpAddress}:{ctx.Connection.RemotePort}";

            if (!limiter.TryAcquireConnection(clientId))
            {
                return Results.Json(new CalculationResponseDto
                {
                    IsSuccess = false,
                    ErrorMessage = "Server busy",
                    VectorClock = new Dictionary<string, int>(vc.ToDictionary())
                });
            }

            try
            {
                metrics.IncrementConnections();
                vc.Merge(dto.VectorClock);
                vc.Tick();
                var before = vc.Clone();

                await Task.Delay(3000);

                if ((dto.A + dto.B) < 0 || rnd.Next(10) == 0)
                {
                    vc.Rollback(before);
                    return Results.Json(new CalculationResponseDto
                    {
                        IsSuccess = false,
                        ErrorMessage = "Operation failed (simulated).",
                        VectorClock = new Dictionary<string, int>(vc.ToDictionary())
                    });
                }

                var res = dto.A * dto.B;
                return Results.Json(new CalculationResponseDto
                {
                    Result = res,
                    IsSuccess = true,
                    VectorClock = new Dictionary<string, int>(vc.ToDictionary())
                });
            }
            finally
            {
                metrics.DecrementConnections();
                limiter.UpdateActivity(clientId);
            }
        });

        // 2PC - Prepare
        app.MapPost("/api/2pc/prepare", (
            TransactionRequestDto dto,
            VectorClock vc,
            TransactionManager txManager) =>
        {
            vc.Merge(dto.VectorClock);
            vc.Tick();

            var canCommit = !(dto.Number < 0 || rnd.Next(10) == 0);

            if (txManager.Prepare(dto.TransactionId, dto.OperationType,
                                 dto.Number, dto.SecondNumber, dto.VectorClock))
            {
                return new PrepareResponseDto
                {
                    TransactionId = dto.TransactionId,
                    CanCommit = canCommit,
                    ErrorMessage = canCommit ? "" : "Simulated failure",
                    VectorClock = new Dictionary<string, int>(vc.ToDictionary())
                };
            }

            return new PrepareResponseDto
            {
                TransactionId = dto.TransactionId,
                CanCommit = false,
                ErrorMessage = "Transaction exists",
                VectorClock = new Dictionary<string, int>(vc.ToDictionary())
            };
        });

        // 2PC - Commit
        app.MapPost("/api/2pc/commit", async (
            CommitRequestDto dto,
            VectorClock vc,
            TransactionManager txManager) =>
        {
            var txState = txManager.GetTransaction(dto.TransactionId);
            if (txState == null)
            {
                return new CommitResponseDto
                {
                    TransactionId = dto.TransactionId,
                    Committed = false,
                    VectorClock = new Dictionary<string, int>(vc.ToDictionary())
                };
            }

            double result = txState.OperationType.ToLower() switch
            {
                "square" => txState.Number * txState.Number,
                "cube" => txState.Number * txState.Number * txState.Number,
                "multiply" => txState.Number * txState.SecondNumber,
                _ => 0
            };

            await Task.Delay(1000);

            if (txManager.Commit(dto.TransactionId, result, out _))
            {
                vc.Tick();
                return new CommitResponseDto
                {
                    TransactionId = dto.TransactionId,
                    Committed = true,
                    Result = result,
                    VectorClock = new Dictionary<string, int>(vc.ToDictionary())
                };
            }

            return new CommitResponseDto
            {
                TransactionId = dto.TransactionId,
                Committed = false,
                VectorClock = new Dictionary<string, int>(vc.ToDictionary())
            };
        });

        Console.WriteLine($"Server {nodeId} started on port {port}");
        await app.RunAsync();
    });
}
