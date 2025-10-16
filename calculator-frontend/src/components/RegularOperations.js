import PropTypes from 'prop-types';
import { useState } from 'react';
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
        number: Number.parseFloat(numberA),
        a: Number.parseFloat(numberA),
        b: Number.parseFloat(numberB),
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
        <label htmlFor="operation-select">Operation:</label>
        <select id="operation-select" value={operation} onChange={(e) => setOperation(e.target.value)}>
          <option value="square">Square (x²)</option>
          <option value="cube">Cube (x³)</option>
          <option value="multiply">Multiply (a × b)</option>
        </select>
      </div>

      <div className="form-group">
        <label htmlFor="number-a-input">Number A:</label>
        <input id="number-a-input" type="number" value={numberA} onChange={(e) => setNumberA(e.target.value)} />
      </div>

      {operation === 'multiply' && (
        <div className="form-group">
          <label htmlFor="number-b-input">Number B:</label>
          <input id="number-b-input" type="number" value={numberB} onChange={(e) => setNumberB(e.target.value)} />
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

RegularOperations.propTypes = {
  server: PropTypes.string.isRequired,
  vectorClock: PropTypes.object.isRequired,
  onVectorClockUpdate: PropTypes.func.isRequired
};

export default RegularOperations;