import axios from 'axios';

const SERVERS = {
  S1: 'http://localhost:5101',
  S2: 'http://localhost:5102',
  S3: 'http://localhost:5103'
};

export const api = {
  // Health Check
  async healthCheck(server) {
    const res = await axios.get(`${SERVERS[server]}/api/health`);
    return res.data;
  },

  // Regular Operations
  async square(server, data) {
    const res = await axios.post(`${SERVERS[server]}/api/calc/square`, data);
    return res.data;
  },

  async cube(server, data) {
    const res = await axios.post(`${SERVERS[server]}/api/calc/cube`, data);
    return res.data;
  },

  async multiply(server, data) {
    const res = await axios.post(`${SERVERS[server]}/api/calc/multiply`, data);
    return res.data;
  },

  // Two-Phase Commit
  async prepare(server, data) {
    const res = await axios.post(`${SERVERS[server]}/api/2pc/prepare`, data);
    return res.data;
  },

  async commit(server, data) {
    const res = await axios.post(`${SERVERS[server]}/api/2pc/commit`, data);
    return res.data;
  },

  // Get all server metrics
  async getAllMetrics() {
    const results = await Promise.allSettled([
      this.healthCheck('S1'),
      this.healthCheck('S2'),
      this.healthCheck('S3')
    ]);
    return results.map((r, i) => ({
      server: `S${i + 1}`,
      data: r.status === 'fulfilled' ? r.value : null,
      error: r.status === 'rejected' ? r.reason : null
    }));
  },

  // Auto select best server (least connections)
  async selectBestServer() {
    const metrics = await this.getAllMetrics();
    const healthy = metrics.filter(m => m.data?.isHealthy);
    
    if (healthy.length === 0) {
      return 'S1'; // fallback
    }

    healthy.sort((a, b) => 
      a.data.activeConnections - b.data.activeConnections
    );

    return healthy[0].server;
  }
};