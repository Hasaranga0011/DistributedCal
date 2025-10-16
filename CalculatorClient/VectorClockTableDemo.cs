using Shared;
using DistCalc.Protos;
using Grpc.Net.Client;

namespace CalculatorClient
{
    /// <summary>
    /// Detailed Vector Clock Demo with Table Format Output
    /// Shows complete before/after states like theoretical examples
    /// </summary>
    public class VectorClockTableDemo
    {
        private readonly Calculator.CalculatorClient _client;
        private readonly VectorClock _vectorClock;

        public VectorClockTableDemo(Calculator.CalculatorClient client, VectorClock vectorClock)
        {
            _client = client;
            _vectorClock = vectorClock;
        }

        public async Task RunDemo()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------");
            Console.WriteLine("-              Vector Clock Evolution Demo (Table Format)                     -");
            Console.WriteLine("--------------------------------------------------------------------------------\n");

            while (true)
            {
                Console.Write("\nEnter number (or blank to exit): ");
                var text = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(text)) break;

                if (!double.TryParse(text, out double num)) continue;

                Console.Write("Operation (square/cube/multiply): ");
                var op = Console.ReadLine()?.Trim().ToLower() ?? "square";

                double secondNum = 0;
                if (op == "multiply")
                {
                    Console.Write("Second number: ");
                    if (!double.TryParse(Console.ReadLine(), out secondNum)) continue;
                }

                await ExecuteOperationWithTable(op, num, secondNum);
            }
        }

        private async Task ExecuteOperationWithTable(string operation, double num, double secondNum)
        {
            Console.WriteLine();
            Console.WriteLine("------------------------------------------------------------------------------------------------");
            Console.WriteLine("- Step  -   Process    -          Event            -      Before       -         After         -");
            Console.WriteLine("------------------------------------------------------------------------------------------------");

            // STEP 1: Client Local Event (Tick)
            var beforeTick = FormatClock(_vectorClock);

            _vectorClock.Tick();
            var afterTick = FormatClock(_vectorClock);

            PrintRow("1", "Client", "Local event (Tick)", beforeTick, afterTick);

            // STEP 2: Client Sends Message
            var beforeSend = FormatClock(_vectorClock);
            PrintRow("2", "Client", $"Send {operation} request", beforeSend, $"{beforeSend} (attach)");

            // Prepare request
            CalculationResponse? response = null;
            var clockBeforeRequest = _vectorClock.Clone();

            // STEP 3: Server Receives and Processes
            Console.WriteLine("------------------------------------------------------------------------------------------------");
            PrintRow("3", "Server", "Receive request", "[Server state]", "Merge + Tick");

            try
            {
                // Send request
                if (operation == "multiply")
                {
                    var req = new MultiplyRequest { A = num, B = secondNum };
                    foreach (var kv in _vectorClock.ToDictionary())
                        req.VectorClock.Add(kv.Key, kv.Value);
                    response = await _client.SlowMultiplyAsync(req);
                }
                else
                {
                    var req = new CalculationRequest { Number = num };
                    foreach (var kv in _vectorClock.ToDictionary())
                        req.VectorClock.Add(kv.Key, kv.Value);
                    response = operation == "cube"
                        ? await _client.CubeAsync(req)
                        : await _client.SquareAsync(req);
                }

                var serverClock = FormatClockFromDict(response.VectorClock);
                PrintRow("", "Server", "Process operation", "", serverClock);

                // STEP 4: Client Receives and Merges
                Console.WriteLine("------------------------------------------------------------------------------------------------");
                var beforeMerge = FormatClock(_vectorClock);
                PrintRow("4", "Client", "Receive response", beforeMerge, "");

                // Show merge operation
                var mergeFormula = $"max({beforeMerge}, {serverClock})";
                PrintRow("", "Client", "Merge server clock", "", "");
                PrintRow("", "  -", mergeFormula, "", "");

                _vectorClock.Merge(response.VectorClock);
                var afterMerge = FormatClock(_vectorClock);
                PrintRow("", "Result", "Merged clock", "", afterMerge);

                Console.WriteLine("------------------------------------------------------------------------------------------------");

                // Display final result
                if (response.IsSuccess)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n- Result: {response.Result}");
                    Console.WriteLine($"- Final Client Clock: {afterMerge}");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n- Operation Failed: {response.ErrorMessage}");
                    Console.WriteLine($"- Clock Rolled Back to: {FormatClock(clockBeforeRequest)}");
                    Console.ResetColor();
                    _vectorClock.Rollback(clockBeforeRequest);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("------------------------------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n- Error: {ex.Message}");
                Console.ResetColor();
            }
        }

        private void PrintRow(string step, string process, string eventDesc, string before, string after)
        {
            // Pad strings to fixed widths for alignment
            step = step.PadRight(5);
            process = process.Length > 12 ? process.Substring(0, 12) : process.PadRight(12);
            eventDesc = eventDesc.Length > 25 ? eventDesc.Substring(0, 25) : eventDesc.PadRight(25);
            before = before.Length > 17 ? before.Substring(0, 17) : before.PadRight(17);
            after = after.Length > 21 ? after.Substring(0, 21) : after.PadRight(21);

            Console.WriteLine($"- {step} - {process} - {eventDesc} - {before} - {after} -");
        }

        private string FormatClock(VectorClock clock)
        {
            var dict = clock.ToDictionary();
            if (dict.Count == 0) return "[empty]";

            var entries = dict.OrderBy(kv => kv.Key)
                             .Select(kv => $"{kv.Key}:{kv.Value}");
            return $"[{string.Join(", ", entries)}]";
        }

        private string FormatClockFromDict(IDictionary<string, int> dict)
        {
            if (dict.Count == 0) return "[empty]";

            var entries = dict.OrderBy(kv => kv.Key)
                             .Select(kv => $"{kv.Key}:{kv.Value}");
            return $"[{string.Join(", ", entries)}]";
        }

        /// <summary>
        /// Show detailed merge operation
        /// </summary>
        public static void DemonstrateVectorClockConcepts()
        {
            Console.WriteLine("\n----------------------------------------------------------------------------------");
            Console.WriteLine("-              Vector Clock Operations - Theoretical Demo                       -");
            Console.WriteLine("----------------------------------------------------------------------------------\n");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("-------------------------------------------------------------------------------");
            Console.WriteLine("- 1. TICK Operation (Local Event)                                            -");
            Console.WriteLine("-    Process increments its own counter                                       -");
            Console.WriteLine("-    Example: [P1:1, P2:0] - Tick(P1) - [P1:2, P2:0]                         -");
            Console.WriteLine("-------------------------------------------------------------------------------\n");

            Console.WriteLine("-------------------------------------------------------------------------------");
            Console.WriteLine("- 2. MERGE Operation (Receive Message)                                       -");
            Console.WriteLine("-    Take maximum of each component                                           -");
            Console.WriteLine("-    Example: max([P1:2, P2:0], [P1:1, P2:3]) = [P1:2, P2:3]                 -");
            Console.WriteLine("-------------------------------------------------------------------------------\n");

            Console.WriteLine("-------------------------------------------------------------------------------");
            Console.WriteLine("- 3. SEND Operation (Attach Clock)                                            -");
            Console.WriteLine("-    Tick first, then attach clock to message                                 -");
            Console.WriteLine("-    Example: [P1:1] - Tick - [P1:2] - Send([P1:2])                          -");
            Console.WriteLine("-------------------------------------------------------------------------------\n");

            Console.WriteLine("-------------------------------------------------------------------------------");
            Console.WriteLine("- 4. ROLLBACK Operation (Error Recovery)                                      -");
            Console.WriteLine("-    Restore clock to previous state                                          -");
            Console.WriteLine("-    Example: [P1:5, P2:3] - Rollback(before) - [P1:4, P2:3]                 -");
            Console.WriteLine("-------------------------------------------------------------------------------");
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}