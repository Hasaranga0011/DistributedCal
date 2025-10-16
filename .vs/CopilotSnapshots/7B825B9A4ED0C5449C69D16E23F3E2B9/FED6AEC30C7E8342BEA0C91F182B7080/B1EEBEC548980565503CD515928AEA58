using Grpc.Net.Client;
using Shared;
using DistCalc.Protos;
using System.Threading.Tasks;
using System.Threading;

Console.WriteLine("Select server port (e.g., 5101, 5102): ");
var port = Console.ReadLine();
if (string.IsNullOrWhiteSpace(port)) port = "5101";
var channel = GrpcChannel.ForAddress($"http://localhost:{port}");
var client = new Calculator.CalculatorClient(channel);

var clientVC = new VectorClock($"C{port}");

Console.WriteLine("Parallel clients? Enter number of clients (1 for single): ");
if (!int.TryParse(Console.ReadLine(), out int parallelClients) || parallelClients < 1) parallelClients = 1;

async Task RunClient(int id)
{
    var localVC = new VectorClock($"C{port}_T{id}");
    while (true)
    {
        Console.Write($"[Client {id}] Number (or blank to exit): ");
        var text = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(text)) break;
        double num;
        if (!double.TryParse(text, out num)) continue;

        Console.Write($"[Client {id}] Operation (square/cube/multiply): ");
        var op = Console.ReadLine()?.Trim().ToLower();
        if (op != "square" && op != "cube" && op != "multiply") op = "square";

        localVC.Tick();
        var before = localVC.Clone();

        CalculationResponse resp = null;
        if (op == "multiply")
        {
            Console.Write($"[Client {id}] Second number: ");
            var bText = Console.ReadLine();
            if (!double.TryParse(bText, out double b)) continue;
            var req = new MultiplyRequest { A = num, B = b };
            foreach (var kv in localVC.ToDictionary()) req.VectorClock.Add(kv.Key, kv.Value);
            resp = await client.SlowMultiplyAsync(req);
        }
        else
        {
            var req = new CalculationRequest { Number = num };
            foreach (var kv in localVC.ToDictionary()) req.VectorClock.Add(kv.Key, kv.Value);
            resp = op == "cube" ? await client.CubeAsync(req) : await client.SquareAsync(req);
        }

        Console.WriteLine($"[Client {id}] Client clock before: {before}");
        Console.WriteLine($"[Client {id}] Server clock returned: {string.Join(", ", resp.VectorClock)}");

        if (resp.IsSuccess)
        {
            localVC.Merge(resp.VectorClock);
            Console.WriteLine($"[Client {id}] OK -> result={resp.Result}, client clock={localVC}");
        }
        else
        {
            localVC.Rollback(before);
            Console.WriteLine($"[Client {id}] Server failed: {resp.ErrorMessage}. Client rolled back to {localVC}");
            // Retry logic
            Console.WriteLine($"[Client {id}] Retrying...");
            if (op == "multiply")
            {
                var req = new MultiplyRequest { A = num, B = double.Parse(Console.ReadLine() ?? "0") };
                foreach (var kv in localVC.ToDictionary()) req.VectorClock.Add(kv.Key, kv.Value);
                resp = await client.SlowMultiplyAsync(req);
            }
            else
            {
                var req = new CalculationRequest { Number = num };
                foreach (var kv in localVC.ToDictionary()) req.VectorClock.Add(kv.Key, kv.Value);
                resp = op == "cube" ? await client.CubeAsync(req) : await client.SquareAsync(req);
            }
            if (resp.IsSuccess)
            {
                localVC.Merge(resp.VectorClock);
                Console.WriteLine($"[Client {id}] OK after retry -> result={resp.Result}, client clock={localVC}");
            }
            else
            {
                Console.WriteLine($"[Client {id}] Retry failed: {resp.ErrorMessage}");
            }
        }
        Console.WriteLine($"[Client {id}] Client clock after: {localVC}");
        Console.WriteLine("---");
    }
}

if (parallelClients == 1)
{
    await RunClient(1);
}
else
{
    var tasks = new Task[parallelClients];
    for (int i = 0; i < parallelClients; i++)
        tasks[i] = Task.Run(() => RunClient(i + 1));
    await Task.WhenAll(tasks);
}
