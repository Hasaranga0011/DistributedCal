using System.Collections.Concurrent;

namespace CalculatorServer.Services
{
    /// <summary>
    /// Manages Two-Phase Commit transactions
    /// Phases: Prepare ? Commit/Abort
    /// </summary>
    public class TransactionManager
    {
        private readonly ConcurrentDictionary<string, TransactionState> _transactions = new();
        private readonly object _lock = new();

        public enum Phase
        {
            Prepared,
            Committed,
            Aborted
        }

        public class TransactionState
        {
            public string TransactionId { get; set; } = string.Empty;
            public Phase CurrentPhase { get; set; }
            public double Number { get; set; }
            public double SecondNumber { get; set; }
            public string OperationType { get; set; } = string.Empty;
            public double Result { get; set; }
            public DateTime CreatedAt { get; set; }
            public Dictionary<string, int> VectorClock { get; set; } = new();
        }

        /// <summary>
        /// Phase 1: Prepare - Check if transaction can be committed
        /// </summary>
        public bool Prepare(string transactionId, string operationType, double number, double secondNumber, Dictionary<string, int> vectorClock)
        {
            lock (_lock)
            {
                if (_transactions.ContainsKey(transactionId))
                {
                    Console.WriteLine($"[TwoPC] Transaction {transactionId} already exists");
                    return false;
                }

                var state = new TransactionState
                {
                    TransactionId = transactionId,
                    CurrentPhase = Phase.Prepared,
                    OperationType = operationType,
                    Number = number,
                    SecondNumber = secondNumber,
                    CreatedAt = DateTime.UtcNow,
                    VectorClock = new Dictionary<string, int>(vectorClock)
                };

                _transactions[transactionId] = state;
                Console.WriteLine($"[TwoPC] PREPARE: Transaction {transactionId} prepared for {operationType}");
                return true;
            }
        }

        /// <summary>
        /// Phase 2a: Commit - Execute and finalize transaction
        /// </summary>
        public bool Commit(string transactionId, double result, out TransactionState? state)
        {
            lock (_lock)
            {
                if (!_transactions.TryGetValue(transactionId, out state))
                {
                    Console.WriteLine($"[TwoPC] COMMIT FAILED: Transaction {transactionId} not found");
                    return false;
                }

                if (state.CurrentPhase != Phase.Prepared)
                {
                    Console.WriteLine($"[TwoPC] COMMIT FAILED: Transaction {transactionId} not in Prepared state");
                    return false;
                }

                state.CurrentPhase = Phase.Committed;
                state.Result = result;
                Console.WriteLine($"[TwoPC] COMMIT: Transaction {transactionId} committed with result={result}");
                return true;
            }
        }

        /// <summary>
        /// Phase 2b: Abort - Rollback transaction
        /// </summary>
        public bool Abort(string transactionId)
        {
            lock (_lock)
            {
                if (!_transactions.TryGetValue(transactionId, out var state))
                {
                    Console.WriteLine($"[TwoPC] ABORT FAILED: Transaction {transactionId} not found");
                    return false;
                }

                state.CurrentPhase = Phase.Aborted;
                Console.WriteLine($"[TwoPC] ABORT: Transaction {transactionId} aborted");
                return true;
            }
        }

        /// <summary>
        /// Get transaction state
        /// </summary>
        public TransactionState? GetTransaction(string transactionId)
        {
            _transactions.TryGetValue(transactionId, out var state);
            return state;
        }

        /// <summary>
        /// Cleanup old transactions (older than 5 minutes)
        /// </summary>
        public void CleanupOldTransactions()
        {
            lock (_lock)
            {
                var now = DateTime.UtcNow;
                var oldTransactions = _transactions
                    .Where(kvp => (now - kvp.Value.CreatedAt).TotalMinutes > 5)
                    .Select(kvp => kvp.Key)
                    .ToList();

                foreach (var txId in oldTransactions)
                {
                    _transactions.TryRemove(txId, out _);
                    Console.WriteLine($"[TwoPC] Cleaned up old transaction: {txId}");
                }
            }
        }
    }
}
