using System;
using System.Collections.Generic;
using System.Linq;

namespace Shared
{
    public class VectorClock
    {
        private readonly object _lock = new();
        private readonly string _nodeId;
        private readonly Dictionary<string, int> _clock;

        public VectorClock(string nodeId)
        {
            _nodeId = nodeId ?? throw new ArgumentNullException(nameof(nodeId));
            _clock = new Dictionary<string, int> { [_nodeId] = 0 };
        }

        private VectorClock(string nodeId, Dictionary<string, int> clockSnapshot)
        {
            _nodeId = nodeId;
            _clock = new Dictionary<string, int>(clockSnapshot);
        }

        public void Merge(IDictionary<string, int> other)
        {
            if (other == null) return;
            lock (_lock)
            {
                foreach (var kv in other)
                {
                    if (_clock.TryGetValue(kv.Key, out var cur))
                        _clock[kv.Key] = Math.Max(cur, kv.Value);
                    else
                        _clock[kv.Key] = kv.Value;
                }
            }
        }

        public void Tick()
        {
            lock (_lock)
            {
                if (!_clock.ContainsKey(_nodeId)) _clock[_nodeId] = 0;
                _clock[_nodeId]++;
            }
        }

        public VectorClock Clone()
        {
            lock (_lock) return new VectorClock(_nodeId, new Dictionary<string, int>(_clock));
        }

        public IDictionary<string, int> ToDictionary()
        {
            lock (_lock) return new Dictionary<string, int>(_clock);
        }

        public void Rollback(VectorClock snapshot)
        {
            if (snapshot == null) return;
            lock (_lock)
            {
                _clock.Clear();
                foreach (var kv in snapshot.ToDictionary()) _clock[kv.Key] = kv.Value;
            }
            // Log the rollback (console for now)
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Rollback performed on {_nodeId}. New clock: {string.Join(", ", _clock.Select(kv => $"{kv.Key}:{kv.Value}"))}");
        }

        public override string ToString()
        {
            // Fixed string formatting, no line breaks inside string
            return string.Join(", ", ToDictionary().Select(kv => $"{kv.Key}:{kv.Value}"));
        }
    }
}
