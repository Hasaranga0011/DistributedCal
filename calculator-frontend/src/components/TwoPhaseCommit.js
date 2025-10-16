import PropTypes from 'prop-types';
import { useState } from 'react';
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
        number: Number.parseFloat(number),
        secondNumber: Number.parseFloat(secondNumber),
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
        <label htmlFor="operation-select-2pc">Operation:</label>
        <select id="operation-select-2pc" value={operation} onChange={(e) => setOperation(e.target.value)}>
          <option value="square">Square</option>
          <option value="cube">Cube</option>
          <option value="multiply">Multiply</option>
        </select>
      </div>

      <div className="form-group">
        <label htmlFor="number-input-2pc">Number:</label>
        <input id="number-input-2pc" type="number" value={number} onChange={(e) => setNumber(e.target.value)} />
      </div>

      {operation === 'multiply' && (
        <div className="form-group">
          <label htmlFor="second-number-input-2pc">Second Number:</label>
          <input id="second-number-input-2pc" type="number" value={secondNumber} onChange={(e) => setSecondNumber(e.target.value)} />
        </div>
      )}

      <button onClick={handleExecute} disabled={loading}>
        {loading ? 'Executing...' : 'Execute Transaction'}
      </button>

      <div className="log">
        <h4>Transaction Log:</h4>
        {log.map((msg, i) => (
          <div key={`log-${i}-${msg.substring(0, 20)}`} className="log-entry">{msg}</div>
        ))}
      </div>
    </div>
  );
}

TwoPhaseCommit.propTypes = {
  server: PropTypes.string.isRequired,
  vectorClock: PropTypes.object.isRequired,
  onVectorClockUpdate: PropTypes.func.isRequired
};

export default TwoPhaseCommit;