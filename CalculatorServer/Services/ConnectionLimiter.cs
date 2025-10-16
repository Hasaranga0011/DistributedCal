using System.Collections.Concurrent;

namespace CalculatorServer.Services
{
    public class ConnectionLimiter
    {
        private readonly object _lock = new();
        private string? _activeClientId = null;
        private DateTime _lastActivity = DateTime.MinValue;
        private readonly TimeSpan _connectionTimeout = TimeSpan.FromMinutes(5);

        public bool TryAcquireConnection(string clientId)
        {
            lock (_lock)
            {
                // Clean up expired connections
                CleanupExpiredConnections();

                // If no active connection, allow this client
                if (_activeClientId == null)
                {
                    _activeClientId = clientId;
                    _lastActivity = DateTime.UtcNow;
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Client {clientId} connected to server");
                    return true;
                }

                // If same client, update activity and allow
                if (_activeClientId == clientId)
                {
                    _lastActivity = DateTime.UtcNow;
                    return true;
                }

                // Different client trying to connect
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Client {clientId} rejected - server busy with {_activeClientId}");
                return false;
            }
        }

        public void ReleaseConnection(string clientId)
        {
            lock (_lock)
            {
                if (_activeClientId == clientId)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Client {clientId} disconnected from server");
                    _activeClientId = null;
                    _lastActivity = DateTime.MinValue;
                }
            }
        }

        public void UpdateActivity(string clientId)
        {
            lock (_lock)
            {
                if (_activeClientId == clientId)
                {
                    _lastActivity = DateTime.UtcNow;
                }
            }
        }

        private void CleanupExpiredConnections()
        {
            if (_activeClientId != null && 
                DateTime.UtcNow - _lastActivity > _connectionTimeout)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Client {_activeClientId} timed out");
                _activeClientId = null;
                _lastActivity = DateTime.MinValue;
            }
        }

        public string GetActiveClient()
        {
            lock (_lock)
            {
                CleanupExpiredConnections();
                return _activeClientId ?? "None";
            }
        }

        public bool HasActiveClient()
        {
            lock (_lock)
            {
                CleanupExpiredConnections();
                return _activeClientId != null;
            }
        }
    }
}