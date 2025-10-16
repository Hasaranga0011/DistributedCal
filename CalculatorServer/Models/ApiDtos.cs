using System.Collections.Generic;

namespace CalculatorServer.Models
{
    public class CalculationRequestDto
    {
        public double Number { get; set; }
        public Dictionary<string, int> VectorClock { get; set; } = new();
    }

    public class MultiplyRequestDto
    {
        public double A { get; set; }
        public double B { get; set; }
        public Dictionary<string, int> VectorClock { get; set; } = new();
    }

    public class CalculationResponseDto
    {
        public double Result { get; set; }
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
        public Dictionary<string, int> VectorClock { get; set; } = new();
    }

    public class TransactionRequestDto
    {
        public string TransactionId { get; set; } = string.Empty;
        public string OperationType { get; set; } = string.Empty;
        public double Number { get; set; }
        public double SecondNumber { get; set; }
        public Dictionary<string, int> VectorClock { get; set; } = new();
    }

    public class PrepareResponseDto
    {
        public string TransactionId { get; set; } = string.Empty;
        public bool CanCommit { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public Dictionary<string, int> VectorClock { get; set; } = new();
    }

    public class CommitRequestDto
    {
        public string TransactionId { get; set; } = string.Empty;
    }

    public class CommitResponseDto
    {
        public string TransactionId { get; set; } = string.Empty;
        public bool Committed { get; set; }
        public double Result { get; set; }
        public Dictionary<string, int> VectorClock { get; set; } = new();
    }

    public class HealthCheckResponseDto
    {
        public string ServerId { get; set; } = string.Empty;
        public bool IsHealthy { get; set; }
        public int ActiveConnections { get; set; }
        public int TotalRequests { get; set; }
        public double AverageResponseTime { get; set; }
    }
}
