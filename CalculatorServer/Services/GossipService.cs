using Shared;
using System.Collections.Concurrent;

namespace CalculatorServer.Services
{
    /// <summary>
    /// Implements Gossip Protocol for clock synchronization
    /// Servers periodically share their vector clocks with random peers
    /// </summary>
    public class GossipService
    {
        private readonly VectorClock _vectorClock;
        private readonly string _nodeId;
        private readonly ConcurrentDictionary<string, string> _knownServers = new();
        private readonly Random _random = new();
        private Timer? _gossipTimer;

        public GossipService(VectorClock vectorClock, string nodeId)
        {
            _vectorClock = vectorClock;
            _nodeId = nodeId;
        }

        /// <summary>
        /// Register known servers for gossiping
        /// </summary>
        public void RegisterServer(string serverId, string address)
        {
            _knownServers[serverId] = address;
            Console.WriteLine($"[Gossip] Registered server {serverId} at {address}");
        }

        /// <summary>
        /// Start periodic gossiping (every 10 seconds)
        /// </summary>
        public void StartGossiping()
        {
            _gossipTimer = new Timer(GossipTick, null, TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(10));
            Console.WriteLine($"[Gossip] Started gossiping for node {_nodeId}");
        }

        /// <summary>
        /// Stop gossiping
        /// </summary>
        public void StopGossiping()
        {
            _gossipTimer?.Dispose();
            Console.WriteLine($"[Gossip] Stopped gossiping for node {_nodeId}");
        }

        /// <summary>
        /// Periodic gossip tick - send clock to random peer
        /// </summary>
        private async void GossipTick(object? state)
        {
            if (_knownServers.IsEmpty)
                return;

            try
            {
                // Pick a random server
                var servers = _knownServers.ToArray();
                var randomServer = servers[_random.Next(servers.Length)];

                Console.WriteLine($"[Gossip] {_nodeId} gossiping to {randomServer.Key}...");

                // In a real implementation, you would make a gRPC call here
                // For now, we just log the action
                var myClock = _vectorClock.ToDictionary();
                Console.WriteLine($"[Gossip] Sending clock from {_nodeId}: {string.Join(", ", myClock.Select(kv => $"{kv.Key}:{kv.Value}"))}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Gossip] Error during gossip: {ex.Message}");
            }
        }

        /// <summary>
        /// Handle incoming gossip from another server
        /// </summary>
        public bool ReceiveGossip(string fromServerId, Dictionary<string, int> theirClock)
        {
            try
            {
                Console.WriteLine($"[Gossip] {_nodeId} received gossip from {fromServerId}");
                Console.WriteLine($"[Gossip] Their clock: {string.Join(", ", theirClock.Select(kv => $"{kv.Key}:{kv.Value}"))}");
                Console.WriteLine($"[Gossip] My clock before: {_vectorClock}");

                // Merge their clock with ours
                _vectorClock.Merge(theirClock);

                Console.WriteLine($"[Gossip] My clock after merge: {_vectorClock}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Gossip] Error receiving gossip: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Get current vector clock for gossiping
        /// </summary>
        public Dictionary<string, int> GetCurrentClock()
        {
            return new Dictionary<string, int>(_vectorClock.ToDictionary());
        }

        /// <summary>
        /// Check if clocks are diverged (difference > threshold)
        /// </summary>
        public bool IsDiverged(Dictionary<string, int> otherClock, int threshold = 5)
        {
            var myClock = new Dictionary<string, int>(_vectorClock.ToDictionary());
            
            foreach (var key in myClock.Keys.Union(otherClock.Keys))
            {
                var myValue = myClock.TryGetValue(key, out var mv) ? mv : 0;
                var theirValue = otherClock.TryGetValue(key, out var tv) ? tv : 0;
                
                if (Math.Abs(myValue - theirValue) > threshold)
                {
                    Console.WriteLine($"[Gossip] DIVERGED: {key} difference = {Math.Abs(myValue - theirValue)}");
                    return true;
                }
            }
            
            return false;
        }
    }
}
