import PropTypes from 'prop-types';
import { useState } from 'react';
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
          />{' '}
          Manual
        </label>
        <label>
          <input 
            type="radio" 
            value="auto" 
            checked={mode === 'auto'}
            onChange={(e) => setMode(e.target.value)}
          />{' '}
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

ServerSelector.propTypes = {
  selectedServer: PropTypes.string.isRequired,
  onServerChange: PropTypes.func.isRequired
};

export default ServerSelector;