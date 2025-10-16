using DistCalc.Protos;
using Grpc.Core;
using Shared;

namespace CalculatorServer.Services
{
    public class CalculatorService : Calculator.CalculatorBase
    {
        private readonly VectorClock _vectorClock;
        private readonly Random _rnd = new();

        public CalculatorService(VectorClock vc)
        {
            _vectorClock = vc;
        }

        private bool SimulateError(double number)
        {
            if (number < 0) return true;   // fail rule for negatives
            return _rnd.Next(4) == 0;      // 25% random fail
        }

        public override async Task<CalculationResponse> Square(CalculationRequest req, ServerCallContext context)
        {
            // 1. merge client clock
            _vectorClock.Merge(req.VectorClock);

            // 2. tick server’s own event
            _vectorClock.Tick();

            // 3. snapshot
            var before = _vectorClock.Clone();

            // 4. delay 2–5 seconds
            await Task.Delay(2000 + _rnd.Next(3000));

            // 5. possible failure
            if (SimulateError(req.Number))
            {
                _vectorClock.Rollback(before);
                return new CalculationResponse
                {
                    IsSuccess = false,
                    ErrorMessage = "Operation failed (simulated).",
                    VectorClock = { _vectorClock.ToDictionary() }
                };
            }

            // 6. compute
            var res = req.Number * req.Number;

            return new CalculationResponse
            {
                Result = res,
                IsSuccess = true,
                VectorClock = { _vectorClock.ToDictionary() }
            };
        }

        public override async Task<CalculationResponse> Cube(CalculationRequest req, ServerCallContext context)
        {
            _vectorClock.Merge(req.VectorClock);
            _vectorClock.Tick();
            var before = _vectorClock.Clone();

            await Task.Delay(2000 + _rnd.Next(3000));

            if (SimulateError(req.Number))
            {
                _vectorClock.Rollback(before);
                return new CalculationResponse
                {
                    IsSuccess = false,
                    ErrorMessage = "Operation failed (simulated).",
                    VectorClock = { _vectorClock.ToDictionary() }
                };
            }

            var res = req.Number * req.Number * req.Number;
            return new CalculationResponse
            {
                Result = res,
                IsSuccess = true,
                VectorClock = { _vectorClock.ToDictionary() }
            };
        }

        public override async Task<CalculationResponse> SlowMultiply(MultiplyRequest req, ServerCallContext context)
        {
            _vectorClock.Merge(req.VectorClock);
            _vectorClock.Tick();
            var before = _vectorClock.Clone();

            await Task.Delay(5000); // fixed 5s delay

            if (SimulateError(req.A + req.B))
            {
                _vectorClock.Rollback(before);
                return new CalculationResponse
                {
                    IsSuccess = false,
                    ErrorMessage = "Operation failed (simulated).",
                    VectorClock = { _vectorClock.ToDictionary() }
                };
            }

            var res = req.A * req.B;
            return new CalculationResponse
            {
                Result = res,
                IsSuccess = true,
                VectorClock = { _vectorClock.ToDictionary() }
            };
        }
    }
}
