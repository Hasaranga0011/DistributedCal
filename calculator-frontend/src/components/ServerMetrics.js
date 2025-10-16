import React, { useState, useEffect } from 'react';
import { api } from '../services/api';

function ServerMetrics() {
  const [metrics, setMetrics] = useState([]);
  const [loading, setLoading] = useState(false);

  const loadMetrics = async () => {
    setLoading(true);
    try {
      const data = await api.getAllMetrics();
      setMetrics(data);
    } catch (err) {
      alert('Failed to load metrics: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadMetrics();
    const interval = setInterval(loadMetrics, 5000); // Auto-refresh every 5s
    return () => clearInterval(interval);
  }, []);

  return (
    <div className="server-metrics">
      <h3>Server Metrics</h3>
      <button onClick={loadMetrics} disabled={loading}>
        {loading ? 'Loading...' : 'Refresh'}
      </button>

      <table className="metrics-table">
        <thead>
          <tr>
            <th>Server</th>
            <th>Status</th>
            <th>Active Connections</th>
            <th>Total Requests</th>
            <th>Avg Response Time</th>
          </tr>
        </thead>
        <tbody>
          {metrics.map((m) => (
            <tr key={m.server}>
              <td><strong>{m.server}</strong></td>
              {m.data ? (
                <>
                  <td className={m.data.isHealthy ? 'healthy' : 'unhealthy'}>
                    {m.data.isHealthy ? '? Healthy' : '? Unhealthy'}
                  </td>
                  <td>{m.data.activeConnections}</td>
                  <td>{m.data.totalRequests}</td>
                  <td>{m.data.averageResponseTime.toFixed(2)}ms</td>
                </>
              ) : (
                <td colSpan="4" className="error">Unavailable</td>
              )}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default ServerMetrics;