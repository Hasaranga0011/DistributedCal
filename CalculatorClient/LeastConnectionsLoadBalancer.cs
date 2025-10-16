using Grpc.Net.Client;
using DistCalc.Protos;

namespace CalculatorClient
{
    /// <summary>
    /// Least Connections Load Balancer
    /// Selects server with fewest active connections
    /// </summary>
    public class LeastConnectionsLoadBalancer
    {
        private readonly List<string> _serverPorts = new() { "5101", "5102", "5103" };
        private readonly string _clientId;

        public LeastConnectionsLoadBalancer(string clientId)
        {
            _clientId = clientId;
        }

        public class ServerHealth
        {
            public string Port { get; set; } = string.Empty;
            public string ServerId { get; set; } = string.Empty;
            public bool IsHealthy { get; set; }
            public int ActiveConnections { get; set; }
            public int TotalRequests { get; set; }
            public double AverageResponseTime { get; set; }
        }

        /// <summary>
        /// Select best server based on least connections
        /// </summary>
        public async Task<string> SelectBestServer()
        {
            Console.WriteLine($"\n[LoadBalancer] Checking server health...");
            var healthChecks = new List<ServerHealth>();

            foreach (var port in _serverPorts)
            {
                try
                {
                    var channel = GrpcChannel.ForAddress($"http://localhost:{port}");
                    var client = new Calculator.CalculatorClient(channel);

                    var request = new HealthCheckRequest { ClientId = _clientId };
                    var response = await client.HealthCheckAsync(request, 
                        deadline: DateTime.UtcNow.AddSeconds(2));

                    var health = new ServerHealth
                    {
                        Port = port,
                        ServerId = response.ServerId,
                        IsHealthy = response.IsHealthy,
                        ActiveConnections = response.ActiveConnections,
                        TotalRequests = response.TotalRequests,
                        AverageResponseTime = response.AverageResponseTime
                    };

                    healthChecks.Add(health);

                    Console.WriteLine($"[LoadBalancer] {response.ServerId} (Port {port}): " +
                                    $"Connections={response.ActiveConnections}, " +
                                    $"Healthy={response.IsHealthy}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[LoadBalancer] Server on port {port} unreachable: {ex.Message}");
                }
            }

            if (healthChecks.Count == 0)
            {
                throw new Exception("No servers available!");
            }

            // Select server with least connections and is healthy
            var bestServer = healthChecks
                .Where(h => h.IsHealthy)
                .OrderBy(h => h.ActiveConnections)
                .ThenBy(h => h.TotalRequests)
                .FirstOrDefault();

            if (bestServer == null)
            {
                bestServer = healthChecks.First();
                Console.WriteLine($"[LoadBalancer] ?? No healthy servers, using fallback");
            }

            Console.WriteLine($"[LoadBalancer] ? Selected {bestServer.ServerId} (Port {bestServer.Port}) " +
                            $"with {bestServer.ActiveConnections} active connections\n");

            return bestServer.Port;
        }

        /// <summary>
        /// Display all server metrics
        /// </summary>
        public async Task DisplayServerMetrics()
        {
            Console.WriteLine("\n=== Server Load Metrics ===");
            
            foreach (var port in _serverPorts)
            {
                try
                {
                    var channel = GrpcChannel.ForAddress($"http://localhost:{port}");
                    var client = new Calculator.CalculatorClient(channel);

                    var request = new HealthCheckRequest { ClientId = _clientId };
                    var response = await client.HealthCheckAsync(request);

                    Console.WriteLine($"\n{response.ServerId} (Port {port}):");
                    Console.WriteLine($"  Status: {(response.IsHealthy ? "? Healthy" : "? Unhealthy")}");
                    Console.WriteLine($"  Active Connections: {response.ActiveConnections}");
                    Console.WriteLine($"  Total Requests: {response.TotalRequests}");
                    Console.WriteLine($"  Avg Response Time: {response.AverageResponseTime:F2}ms");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Port {port}]: ? Unavailable ({ex.Message})");
                }
            }
            
            Console.WriteLine("\n===========================\n");
        }
    }
}
