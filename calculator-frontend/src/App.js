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
        <p>Vector Clocks � Two-Phase Commit � Load Balancing</p>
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