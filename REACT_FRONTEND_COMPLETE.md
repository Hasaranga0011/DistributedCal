# React Frontend - Complete Implementation Guide

## ?? ??? ???????? React Frontend ??

?? guide ????? ??? ???????? CalculatorClient ???? React web frontend ???? ??? ????? ????????.

---

## ?? Setup Instructions

### Step 1: React App Create ?????

```bash
# ??? solution root ??? (E:\6 Semester\PDC\9.2\9\)
cd "E:\6 Semester\PDC\9.2\9"
npx create-react-app calculator-frontend
cd calculator-frontend
npm install axios
```

### Step 2: Project Structure

```
calculator-frontend/
??? public/
??? src/
?   ??? components/
?   ?   ??? ServerSelector.js
?   ?   ??? RegularOperations.js
?   ?   ??? TwoPhaseCommit.js
?   ?   ??? VectorClockTable.js
?   ?   ??? ServerMetrics.js
?   ??? services/
?   ?   ??? api.js
?   ??? App.js
?   ??? App.css
?   ??? index.js
??? package.json
```

---

## ?? Complete Source Code

### 1. API Service (`src/services/api.js`)

?? file ?? `src` folder ??? `services` folder ???? ???? ????? create ?????:

```javascript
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
    const healthy = metrics.filter(m => m.data && m.data.isHealthy);
    
    if (healthy.length === 0) {
      return 'S1'; // fallback
    }

    healthy.sort((a, b) => 
      a.data.activeConnections - b.data.activeConnections
    );

    return healthy[0].server;
  }
};
```

### 2. Main App Component (`src/App.js`)

?? file ?? replace ?????:

```javascript
import React, { useState } from 'react';
import './App.css';
import ServerSelector from './components/ServerSelector';
import RegularOperations from './components/RegularOperations';
import TwoPhaseCommit from './components/TwoPhaseCommit';
import VectorClockTable from './components/VectorClockTable';
import ServerMetrics from './components/ServerMetrics';

function App() {
  const [mode, setMode] = useState('regular');
  const [selectedServer, setSelectedServer] = useState('S1');
  const [vectorClock, setVectorClock] = useState({ CWEB: 0 });

  return (
    <div className="App">
      <header className="App-header">
        <h1>?? Distributed Calculator</h1>
        <p>Vector Clocks • Two-Phase Commit • Load Balancing</p>
      </header>

      <ServerSelector 
        selectedServer={selectedServer}
        onServerChange={setSelectedServer}
      />

      <div className="mode-selector">
        <button onClick={() => setMode('regular')} 
                className={mode === 'regular' ? 'active' : ''}>
          Regular Operations
        </button>
        <button onClick={() => setMode('2pc')}
                className={mode === '2pc' ? 'active' : ''}>
          Two-Phase Commit
        </button>
        <button onClick={() => setMode('table')}
                className={mode === 'table' ? 'active' : ''}>
          Vector Clock Table
        </button>
        <button onClick={() => setMode('metrics')}
                className={mode === 'metrics' ? 'active' : ''}>
          Server Metrics
        </button>
      </div>

      <div className="content">
        {mode === 'regular' && (
          <RegularOperations 
            server={selectedServer}
            vectorClock={vectorClock}
            onVectorClockUpdate={setVectorClock}
          />
        )}
        {mode === '2pc' && (
          <TwoPhaseCommit 
            server={selectedServer}
            vectorClock={vectorClock}
            onVectorClockUpdate={setVectorClock}
          />
        )}
        {mode === 'table' && (
          <VectorClockTable 
            server={selectedServer}
            vectorClock={vectorClock}
            onVectorClockUpdate={setVectorClock}
          />
        )}
        {mode === 'metrics' && (
          <ServerMetrics />
        )}
      </div>
    </div>
  );
}

export default App;
```

### 3. Server Selector Component (`src/components/ServerSelector.js`)

`src/components` folder ???? ???? ?? files create ?????:

```javascript
import React, { useState } from 'react';
import { api } from '../services/api';

function ServerSelector({ selectedServer, onServerChange }) {
  const [mode, setMode] = useState('manual');
  const [loading, setLoading] = useState(false);

  const handleAutoSelect = async () => {
    setLoading(true);
    try {
      const best = await api.selectBestServer();
      onServerChange(best);
      alert(`Auto-selected ${best} (least connections)`);
    } catch (err) {
      alert('Failed to auto-select: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="server-selector">
      <h3>Server Selection</h3>
      <div>
        <label>
          <input 
            type="radio" 
            value="manual" 
            checked={mode === 'manual'}
            onChange={(e) => setMode(e.target.value)}
          />
          Manual
        </label>
        <label>
          <input 
            type="radio" 
            value="auto" 
            checked={mode === 'auto'}
            onChange={(e) => setMode(e.target.value)}
          />
          Auto (Load Balancing)
        </label>
      </div>

      {mode === 'manual' ? (
        <select value={selectedServer} onChange={(e) => onServerChange(e.target.value)}>
          <option value="S1">S1 (Port 5101)</option>
          <option value="S2">S2 (Port 5102)</option>
          <option value="S3">S3 (Port 5103)</option>
        </select>
      ) : (
        <button onClick={handleAutoSelect} disabled={loading}>
          {loading ? 'Selecting...' : 'Select Best Server'}
        </button>
      )}

      <div className="selected-server">
        Connected to: <strong>{selectedServer}</strong>
      </div>
    </div>
  );
}

export default ServerSelector;
```

### 4. Regular Operations Component (`src/components/RegularOperations.js`)

```javascript
import React, { useState } from 'react';
import { api } from '../services/api';

function RegularOperations({ server, vectorClock, onVectorClockUpdate }) {
  const [operation, setOperation] = useState('square');
  const [numberA, setNumberA] = useState('5');
  const [numberB, setNumberB] = useState('2');
  const [result, setResult] = useState(null);
  const [loading, setLoading] = useState(false);

  const tickClock = () => {
    const newClock = { ...vectorClock };
    newClock.CWEB = (newClock.CWEB || 0) + 1;
    return newClock;
  };

  const mergeClock = (serverClock) => {
    const merged = { ...vectorClock };
    for (const [key, val] of Object.entries(serverClock)) {
      merged[key] = Math.max(merged[key] || 0, val);
    }
    return merged;
  };

  const handleCalculate = async () => {
    setLoading(true);
    setResult(null);

    try {
      const newClock = tickClock();
      const data = {
        number: parseFloat(numberA),
        a: parseFloat(numberA),
        b: parseFloat(numberB),
        vectorClock: newClock
      };

      let response;
      if (operation === 'square') {
        response = await api.square(server, data);
      } else if (operation === 'cube') {
        response = await api.cube(server, data);
      } else {
        response = await api.multiply(server, data);
      }

      if (response.isSuccess) {
        const mergedClock = mergeClock(response.vectorClock);
        onVectorClockUpdate(mergedClock);
        setResult({ success: true, value: response.result, clock: mergedClock });
      } else {
        setResult({ success: false, error: response.errorMessage });
      }
    } catch (err) {
      setResult({ success: false, error: err.message });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="regular-operations">
      <h3>Regular Operations</h3>
      
      <div className="form-group">
        <label>Operation:</label>
        <select value={operation} onChange={(e) => setOperation(e.target.value)}>
          <option value="square">Square (x²)</option>
          <option value="cube">Cube (x³)</option>
          <option value="multiply">Multiply (a × b)</option>
        </select>
      </div>

      <div className="form-group">
        <label>Number A:</label>
        <input type="number" value={numberA} onChange={(e) => setNumberA(e.target.value)} />
      </div>

      {operation === 'multiply' && (
        <div className="form-group">
          <label>Number B:</label>
          <input type="number" value={numberB} onChange={(e) => setNumberB(e.target.value)} />
        </div>
      )}

      <button onClick={handleCalculate} disabled={loading}>
        {loading ? 'Calculating...' : 'Calculate'}
      </button>

      {result && (
        <div className={`result ${result.success ? 'success' : 'error'}`}>
          {result.success ? (
            <>
              <h4>? Result: {result.value}</h4>
              <div>Vector Clock: {JSON.stringify(result.clock)}</div>
            </>
          ) : (
            <h4>? Error: {result.error}</h4>
          )}
        </div>
      )}

      <div className="current-clock">
        <strong>Current Vector Clock:</strong> {JSON.stringify(vectorClock)}
      </div>
    </div>
  );
}

export default RegularOperations;
```

### 5. Two-Phase Commit Component (`src/components/TwoPhaseCommit.js`)

```javascript
import React, { useState } from 'react';
import { api } from '../services/api';

function TwoPhaseCommit({ server, vectorClock, onVectorClockUpdate }) {
  const [operation, setOperation] = useState('square');
  const [number, setNumber] = useState('5');
  const [secondNumber, setSecondNumber] = useState('2');
  const [log, setLog] = useState([]);
  const [loading, setLoading] = useState(false);

  const addLog = (msg) => setLog(prev => [...prev, `[${new Date().toLocaleTimeString()}] ${msg}`]);

  const handleExecute = async () => {
    setLoading(true);
    setLog([]);

    const txId = `tx_${Date.now()}`;
    addLog(`Starting transaction ${txId}`);

    try {
      // Phase 1: Prepare
      addLog('Phase 1: PREPARE');
      const prepareRes = await api.prepare(server, {
        transactionId: txId,
        operationType: operation,
        number: parseFloat(number),
        secondNumber: parseFloat(secondNumber),
        vectorClock
      });

      addLog(`Prepare response: CanCommit=${prepareRes.canCommit}`);

      if (!prepareRes.canCommit) {
        addLog(`Phase 2: ABORT (${prepareRes.errorMessage})`);
        addLog('? Transaction ABORTED');
        return;
      }

      // Phase 2: Commit
      addLog('Phase 2: COMMIT');
      const commitRes = await api.commit(server, {
        transactionId: txId
      });

      if (commitRes.committed) {
        addLog(`? Transaction COMMITTED`);
        addLog(`Result: ${commitRes.result}`);
        const merged = { ...vectorClock };
        for (const [k, v] of Object.entries(commitRes.vectorClock)) {
          merged[k] = Math.max(merged[k] || 0, v);
        }
        onVectorClockUpdate(merged);
      } else {
        addLog('? Commit FAILED');
      }
    } catch (err) {
      addLog(`? Error: ${err.message}`);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="two-phase-commit">
      <h3>Two-Phase Commit Demo</h3>

      <div className="form-group">
        <label>Operation:</label>
        <select value={operation} onChange={(e) => setOperation(e.target.value)}>
          <option value="square">Square</option>
          <option value="cube">Cube</option>
          <option value="multiply">Multiply</option>
        </select>
      </div>

      <div className="form-group">
        <label>Number:</label>
        <input type="number" value={number} onChange={(e) => setNumber(e.target.value)} />
      </div>

      {operation === 'multiply' && (
        <div className="form-group">
          <label>Second Number:</label>
          <input type="number" value={secondNumber} onChange={(e) => setSecondNumber(e.target.value)} />
        </div>
      )}

      <button onClick={handleExecute} disabled={loading}>
        {loading ? 'Executing...' : 'Execute Transaction'}
      </button>

      <div className="log">
        <h4>Transaction Log:</h4>
        {log.map((msg, i) => (
          <div key={i} className="log-entry">{msg}</div>
        ))}
      </div>
    </div>
  );
}

export default TwoPhaseCommit;
```

### 6. Vector Clock Table Component (`src/components/VectorClockTable.js`)

```javascript
import React, { useState } from 'react';
import { api } from '../services/api';

function VectorClockTable({ server, vectorClock, onVectorClockUpdate }) {
  const [operation, setOperation] = useState('square');
  const [number, setNumber] = useState('5');
  const [steps, setSteps] = useState([]);
  const [loading, setLoading] = useState(false);

  const formatClock = (clock) => {
    return Object.entries(clock).map(([k,v]) => `${k}:${v}`).join(', ');
  };

  const handleExecute = async () => {
    setLoading(true);
    const newSteps = [];

    try {
      // Step 1: Client Tick
      const newClock = { ...vectorClock };
      newClock.CWEB = (newClock.CWEB || 0) + 1;

      newSteps.push({
        step: 1,
        process: 'Client',
        event: 'Local event (Tick)',
        before: formatClock(vectorClock),
        after: formatClock(newClock)
      });

      // Step 2: Send
      newSteps.push({
        step: 2,
        process: 'Client',
        event: `Send ${operation} request`,
        before: formatClock(newClock),
        after: `${formatClock(newClock)} (attached)`
      });

      // Step 3: Server processes
      const data = { number: parseFloat(number), vectorClock: newClock };
      let response;

      if (operation === 'square') {
        response = await api.square(server, data);
      } else if (operation === 'cube') {
        response = await api.cube(server, data);
      } else {
        response = await api.multiply(server, { a: parseFloat(number), b: 2, vectorClock: newClock });
      }

      newSteps.push({
        step: 3,
        process: 'Server',
        event: 'Receive + Process',
        before: `[Server state]`,
        after: formatClock(response.vectorClock)
      });

      // Step 4: Client receives and merges
      if (response.isSuccess) {
        const merged = { ...newClock };
        for (const [k,v] of Object.entries(response.vectorClock)) {
          merged[k] = Math.max(merged[k] || 0, v);
        }

        newSteps.push({
          step: 4,
          process: 'Client',
          event: 'Receive + Merge',
          before: formatClock(newClock),
          after: formatClock(merged)
        });

        onVectorClockUpdate(merged);
        newSteps.push({
          step: '?',
          process: 'Result',
          event: `${response.result}`,
          before: '',
          after: formatClock(merged)
        });
      }

      setSteps(newSteps);
    } catch (err) {
      alert('Error: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="vector-clock-table">
      <h3>Vector Clock Table Format Demo</h3>

      <div className="form-group">
        <label>Operation:</label>
        <select value={operation} onChange={(e) => setOperation(e.target.value)}>
          <option value="square">Square</option>
          <option value="cube">Cube</option>
        </select>
      </div>

      <div className="form-group">
        <label>Number:</label>
        <input type="number" value={number} onChange={(e) => setNumber(e.target.value)} />
      </div>

      <button onClick={handleExecute} disabled={loading}>
        {loading ? 'Executing...' : 'Execute & Show Table'}
      </button>

      {steps.length > 0 && (
        <table className="clock-table">
          <thead>
            <tr>
              <th>Step</th>
              <th>Process</th>
              <th>Event</th>
              <th>Before</th>
              <th>After</th>
            </tr>
          </thead>
          <tbody>
            {steps.map((s, i) => (
              <tr key={i}>
                <td>{s.step}</td>
                <td>{s.process}</td>
                <td>{s.event}</td>
                <td>{s.before}</td>
                <td>{s.after}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}

export default VectorClockTable;
```

### 7. Server Metrics Component (`src/components/ServerMetrics.js`)

```javascript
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
```

### 8. Styles (`src/App.css`)

?? file ?? replace ?????:

```css
.App {
  max-width: 1200px;
  margin: 0 auto;
  padding: 20px;
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
}

.App-header {
  text-align: center;
  padding: 20px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  border-radius: 10px;
  margin-bottom: 30px;
}

.App-header h1 {
  margin: 0;
  font-size: 2.5em;
}

.App-header p {
  margin: 10px 0 0 0;
  opacity: 0.9;
}

.server-selector {
  background: #f8f9fa;
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 20px;
}

.server-selector select,
.server-selector button {
  padding: 8px 16px;
  font-size: 16px;
  margin: 10px 5px;
}

.server-selector label {
  margin: 0 15px 0 5px;
}

.selected-server {
  margin-top: 10px;
  font-size: 18px;
}

.mode-selector {
  display: flex;
  gap: 10px;
  margin-bottom: 20px;
  flex-wrap: wrap;
}

.mode-selector button {
  flex: 1;
  padding: 15px;
  border: 2px solid #ddd;
  background: white;
  cursor: pointer;
  border-radius: 8px;
  font-size: 16px;
  transition: all 0.3s;
}

.mode-selector button:hover {
  background: #f0f0f0;
}

.mode-selector button.active {
  background: #667eea;
  color: white;
  border-color: #667eea;
}

.content {
  background: white;
  padding: 30px;
  border-radius: 10px;
  box-shadow: 0 2px 10px rgba(0,0,0,0.1);
}

.form-group {
  margin-bottom: 15px;
}

.form-group label {
  display: block;
  margin-bottom: 5px;
  font-weight: bold;
}

.form-group input,
.form-group select {
  width: 100%;
  max-width: 400px;
  padding: 10px;
  border: 1px solid #ddd;
  border-radius: 5px;
  font-size: 16px;
}

button {
  background: #667eea;
  color: white;
  border: none;
  padding: 12px 30px;
  border-radius: 5px;
  cursor: pointer;
  font-size: 16px;
  margin: 10px 5px 10px 0;
}

button:hover:not(:disabled) {
  background: #5568d3;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.result {
  margin-top: 20px;
  padding: 20px;
  border-radius: 8px;
}

.result.success {
  background: #d4edda;
  border: 1px solid #c3e6cb;
  color: #155724;
}

.result.error {
  background: #f8d7da;
  border: 1px solid #f5c6cb;
  color: #721c24;
}

.log {
  margin-top: 20px;
  background: #f8f9fa;
  padding: 15px;
  border-radius: 8px;
  max-height: 400px;
  overflow-y: auto;
}

.log-entry {
  font-family: 'Courier New', monospace;
  padding: 5px;
  border-bottom: 1px solid #dee2e6;
}

.clock-table,
.metrics-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 20px;
}

.clock-table th,
.clock-table td,
.metrics-table th,
.metrics-table td {
  border: 1px solid #ddd;
  padding: 12px;
  text-align: left;
}

.clock-table th,
.metrics-table th {
  background: #667eea;
  color: white;
}

.clock-table tbody tr:nth-child(even),
.metrics-table tbody tr:nth-child(even) {
  background: #f8f9fa;
}

.healthy {
  color: #28a745;
  font-weight: bold;
}

.unhealthy {
  color: #dc3545;
  font-weight: bold;
}

.current-clock {
  margin-top: 20px;
  padding: 15px;
  background: #e9ecef;
  border-radius: 5px;
  font-family: 'Courier New', monospace;
}
```

---

## ?? Run ?????? ???????

### Step 1: Backend Servers Start ?????

```bash
# Terminal 1 (Visual Studio Terminal ?? PowerShell)
cd "E:\6 Semester\PDC\9.2\9"
dotnet run --project CalculatorServer/CalculatorServer.csproj
```

### Step 2: React Frontend Start ?????

```bash
# Terminal 2 (?? PowerShell window ????)
cd "E:\6 Semester\PDC\9.2\9\calculator-frontend"
npm start
```

Browser ?? automatically `http://localhost:3000` open ????.

---

## ? Features Demo

### 1. Regular Operations
- Server select ????? (manual or auto)
- Operation choose ????? (square/cube/multiply)
- Number enter ?????
- Calculate click ?????
- Result ?? vector clock ?? ????????

### 2. Two-Phase Commit
- Operation select ?????
- Number enter ?????
- Execute Transaction click ?????
- Prepare ? Commit/Abort log ?? ?????

### 3. Vector Clock Table
- Operation choose ?????
- Number enter ?????
- Execute & Show Table click ?????
- Step-by-step table ?? ?????

### 4. Server Metrics
- Real-time server statistics
- Auto-refresh every 5s
- Active connections, requests, health status

---

## ?? Success!

??? distributed calculator ???? complete web application ????!

**Features:**
- ? ?????? operation modes
- ? Interactive modern UI
- ? Real-time updates
- ? Vector clock visualization
- ? Load balancing support
- ? Server metrics dashboard

**Your project is production-ready with a React frontend!** ??
