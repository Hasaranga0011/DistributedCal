using Grpc.Net.Client;
using DistCalc.Protos;
using Shared;

namespace CalculatorClient
{
    /// <summary>
    /// Helper class for Two-Phase Commit transactions
    /// </summary>
    public class TwoPhaseCommitClient
    {
        private readonly Calculator.CalculatorClient _client;
        private readonly VectorClock _vectorClock;

        public TwoPhaseCommitClient(Calculator.CalculatorClient client, VectorClock vectorClock)
        {
            _client = client;
            _vectorClock = vectorClock;
        }

        public async Task<(bool success, double result)> ExecuteTransaction(string operation, double number, double secondNumber = 0)
        {
            var transactionId = Guid.NewGuid().ToString();
            Console.WriteLine($"\n[2PC] Starting transaction {transactionId}");
            Console.WriteLine($"[2PC] Operation: {operation}, Number: {number}");

            try
            {
                // Phase 1: PREPARE
                Console.WriteLine($"[2PC] Phase 1: PREPARE");
                
                _vectorClock.Tick();
                var prepareRequest = new TransactionRequest
                {
                    TransactionId = transactionId,
                    OperationType = operation,
                    Number = number,
                    SecondNumber = secondNumber
                };
                
                foreach (var kv in _vectorClock.ToDictionary())
                {
                    prepareRequest.VectorClock.Add(kv.Key, kv.Value);
                }

                var prepareResponse = await _client.PrepareAsync(prepareRequest);
                _vectorClock.Merge(prepareResponse.VectorClock);

                Console.WriteLine($"[2PC] Prepare response: CanCommit={prepareResponse.CanCommit}");
                Console.WriteLine($"[2PC] Vector clock after prepare: {_vectorClock}");

                if (!prepareResponse.CanCommit)
                {
                    // Phase 2: ABORT
                    Console.WriteLine($"[2PC] Phase 2: ABORT (prepare failed)");
                    Console.WriteLine($"[2PC] Error: {prepareResponse.ErrorMessage}");
                    
                    var abortRequest = new AbortRequest { TransactionId = transactionId };
                    var abortResponse = await _client.AbortAsync(abortRequest);
                    
                    Console.WriteLine($"[2PC] Transaction ABORTED: {abortResponse.Aborted}");
                    return (false, 0);
                }

                // Phase 2: COMMIT
                Console.WriteLine($"[2PC] Phase 2: COMMIT");
                
                var commitRequest = new CommitRequest { TransactionId = transactionId };
                var commitResponse = await _client.CommitAsync(commitRequest);
                
                _vectorClock.Merge(commitResponse.VectorClock);

                Console.WriteLine($"[2PC] Commit response: Committed={commitResponse.Committed}");
                Console.WriteLine($"[2PC] Result: {commitResponse.Result}");
                Console.WriteLine($"[2PC] Vector clock after commit: {_vectorClock}");

                if (commitResponse.Committed)
                {
                    Console.WriteLine($"[2PC] ? Transaction COMMITTED successfully");
                    return (true, commitResponse.Result);
                }
                else
                {
                    Console.WriteLine($"[2PC] ? Transaction FAILED to commit");
                    return (false, 0);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[2PC] ? Transaction FAILED with exception: {ex.Message}");
                
                try
                {
                    var abortRequest = new AbortRequest { TransactionId = transactionId };
                    await _client.AbortAsync(abortRequest);
                }
                catch { }
                
                return (false, 0);
            }
        }
    }
}
