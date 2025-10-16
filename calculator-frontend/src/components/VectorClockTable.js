import PropTypes from 'prop-types';
import { useState } from 'react';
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

      const step1 = {
        step: 1,
        process: 'Client',
        event: 'Local event (Tick)',
        before: formatClock(vectorClock),
        after: formatClock(newClock)
      };

      // Step 2: Send
      const step2 = {
        step: 2,
        process: 'Client',
        event: `Send ${operation} request`,
        before: formatClock(newClock),
        after: `${formatClock(newClock)} (attached)`
      };

      newSteps.push(step1, step2);

      // Step 3: Server processes
      const data = { number: Number.parseFloat(number), vectorClock: newClock };
      let response;

      if (operation === 'square') {
        response = await api.square(server, data);
      } else if (operation === 'cube') {
        response = await api.cube(server, data);
      } else {
        response = await api.multiply(server, { a: Number.parseFloat(number), b: 2, vectorClock: newClock });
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

        const step4 = {
          step: 4,
          process: 'Client',
          event: 'Receive + Merge',
          before: formatClock(newClock),
          after: formatClock(merged)
        };

        const resultStep = {
          step: '✓',
          process: 'Result',
          event: `${response.result}`,
          before: '',
          after: formatClock(merged)
        };

        newSteps.push(step4, resultStep);
        onVectorClockUpdate(merged);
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
        <label htmlFor="operation-select-table">Operation:</label>
        <select id="operation-select-table" value={operation} onChange={(e) => setOperation(e.target.value)}>
          <option value="square">Square</option>
          <option value="cube">Cube</option>
        </select>
      </div>

      <div className="form-group">
        <label htmlFor="number-input-table">Number:</label>
        <input id="number-input-table" type="number" value={number} onChange={(e) => setNumber(e.target.value)} />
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
            {steps.map((s) => (
              <tr key={`${s.step}-${s.process}-${s.event}`}>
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

VectorClockTable.propTypes = {
  server: PropTypes.string.isRequired,
  vectorClock: PropTypes.object.isRequired,
  onVectorClockUpdate: PropTypes.func.isRequired
};

export default VectorClockTable;