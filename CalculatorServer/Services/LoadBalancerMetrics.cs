using System.Collections.Concurrent;

namespace CalculatorServer.Services
{
    /// <summary>
    /// Tracks server load and connection metrics for load balancing
    /// </summary>
    public class LoadBalancerMetrics
    {
        private readonly ConcurrentDictionary<string, ServerMetrics> _serverMetrics = new();
        private readonly string _nodeId;

        public LoadBalancerMetrics(string nodeId)
        {
            _nodeId = nodeId;
            _serverMetrics[nodeId] = new ServerMetrics { NodeId = nodeId };
        }

        public class ServerMetrics
        {
            public string NodeId { get; set; } = string.Empty;
            public int ActiveConnections { get; set; }
            public int TotalRequests { get; set; }
            public DateTime LastRequestTime { get; set; }
            public bool IsHealthy { get; set; } = true;
            public double AverageResponseTime { get; set; }
        }

        /// <summary>
        /// Increment active connections
        /// </summary>
        public void IncrementConnections()
        {
            if (_serverMetrics.TryGetValue(_nodeId, out var metrics))
            {
                metrics.ActiveConnections++;
                metrics.TotalRequests++;
                metrics.LastRequestTime = DateTime.UtcNow;
            }
        }

        /// <summary>
        /// Decrement active connections
        /// </summary>
        public void DecrementConnections()
        {
            if (_serverMetrics.TryGetValue(_nodeId, out var metrics))
            {
                metrics.ActiveConnections = Math.Max(0, metrics.ActiveConnections - 1);
            }
        }

        /// <summary>
        /// Get current metrics
        /// </summary>
        public ServerMetrics GetMetrics()
        {
            return _serverMetrics.TryGetValue(_nodeId, out var metrics) 
                ? metrics 
                : new ServerMetrics { NodeId = _nodeId };
        }

        /// <summary>
        /// Update health status
        /// </summary>
        public void UpdateHealth(bool isHealthy)
        {
            if (_serverMetrics.TryGetValue(_nodeId, out var metrics))
            {
                metrics.IsHealthy = isHealthy;
            }
        }

        /// <summary>
        /// Get load score (lower is better)
        /// </summary>
        public int GetLoadScore()
        {
            if (_serverMetrics.TryGetValue(_nodeId, out var metrics))
            {
                return metrics.ActiveConnections;
            }
            return int.MaxValue;
        }
    }
}
