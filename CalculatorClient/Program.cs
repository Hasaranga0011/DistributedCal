using Grpc.Net.Client;
using Shared;
using DistCalc.Protos;
using System.Threading.Tasks;
using System.Threading;
using CalculatorClient;

Console.WriteLine("=== Distributed Calculator Client ===");

// Load Balancer setup
var clientId = $"Client_{Guid.NewGuid().ToString()[..8]}";
var loadBalancer = new LeastConnectionsLoadBalancer(clientId);

Console.WriteLine("\nSelect connection mode:");
Console.WriteLine("1. Manual (Select server port)");
Console.WriteLine("2. Automatic Load Balancing (Least Connections)");
Console.Write("Choice (1 or 2): ");
var connectionMode = Console.ReadLine();

string port;
if (connectionMode == "2")
{
    // Automatic load balancing
    Console.WriteLine("\n[LoadBalancer] Automatic server selection enabled");
    port = await loadBalancer.SelectBestServer();
}
else
{
    // Manual selection
    Console.WriteLine("Select server port (e.g., 5101, 5102, 5103): ");
    port = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(port)) port = "5101";
}

var channel = GrpcChannel.ForAddress($"http://localhost:{port}");
var client = new Calculator.CalculatorClient(channel);
var clientVC = new VectorClock($"C{port}");

Console.WriteLine($"\nConnected to server on port {port}");
Console.WriteLine("\nSelect operation mode:");
Console.WriteLine("1. Regular Operations");
Console.WriteLine("2. Two-Phase Commit Demo");
Console.WriteLine("3. Show Server Metrics");
Console.WriteLine("4. Detailed Vector Clock Demo (Table Format)");
Console.Write("Choice (1, 2, 3, or 4): ");
var mode = Console.ReadLine();

if (mode == "3")
{
    // Show metrics and exit
    await loadBalancer.DisplayServerMetrics();
    return;
}

if (mode == "4")
{
    VectorClockTableDemo.DemonstrateVectorClockConcepts();
    var tableDemo = new VectorClockTableDemo(client, clientVC);
    await tableDemo.RunDemo();
    return;
}

if (mode == "2")
{
    // Two-Phase Commit Demo
    await RunTwoPhaseCommitDemo(client, clientVC);
}
else
{
    // Regular operations
   /* Console.WriteLine("Parallel clients? Enter number of clients (1 for single): ");*/
    if (!int.TryParse(Console.ReadLine(), out int parallelClients) || parallelClients < 1) parallelClients = 1;

    if (parallelClients == 1)
    {
        await RunClient(1, port, client, clientVC);
    }
    else
    {
        var tasks = new Task[parallelClients];
        for (int i = 0; i < parallelClients; i++)
        {
            var id = i + 1;
            tasks[i] = Task.Run(() => RunClient(id, port, client, clientVC));
        }
        await Task.WhenAll(tasks);
    }
}

async Task RunTwoPhaseCommitDemo(Calculator.CalculatorClient client, VectorClock vc)
{
    Console.WriteLine("\n=== Two-Phase Commit Demo ===");
    var tpcClient = new TwoPhaseCommitClient(client, vc);

    while (true)
    {
        Console.Write("\nNumber (or blank to exit): ");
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

        var (success, result) = await tpcClient.ExecuteTransaction(op, num, secondNum);
        
        if (success)
        {
            Console.WriteLine($"\n✓ Final Result: {result}");
        }
        else
        {
            Console.WriteLine($"\n✗ Transaction Failed");
        }
        Console.WriteLine("---");
    }
}

async Task RunClient(int id, string port, Calculator.CalculatorClient client, VectorClock sharedVC)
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

        double secondNum = 0;
        if (op == "multiply")
        {
            Console.Write($"[Client {id}] Second number: ");
            var bText = Console.ReadLine();
            if (!double.TryParse(bText, out secondNum)) continue;
        }

        localVC.Tick();
        var before = localVC.Clone();

        CalculationResponse resp = null;
        
        resp = await PerformOperation(op, num, secondNum, localVC, client);

        Console.WriteLine($"[Client {id}] Client clock before: {before}");
        Console.WriteLine($"[Client {id}] Server clock returned: {string.Join(", ", resp.VectorClock.Select(kv => $"[{kv.Key}, {kv.Value}]"))}");

        if (resp.IsSuccess)
        {
            localVC.Merge(resp.VectorClock);
            Console.WriteLine($"[Client {id}] OK -> result={resp.Result}, client clock={localVC}");
        }
        else
        {
            localVC.Rollback(before);
            Console.WriteLine($"[Client {id}] Server failed: {resp.ErrorMessage}. Client rolled back to {localVC}");
            
            Console.WriteLine($"[Client {id}] Retrying...");
            await Task.Delay(1000);
            
            localVC.Tick();
            resp = await PerformOperation(op, num, secondNum, localVC, client);
            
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

async Task<CalculationResponse> PerformOperation(string op, double num, double secondNum, VectorClock vc, Calculator.CalculatorClient client)
{
    if (op == "multiply")
    {
        var req = new MultiplyRequest { A = num, B = secondNum };
        foreach (var kv in vc.ToDictionary()) req.VectorClock.Add(kv.Key, kv.Value);
        return await client.SlowMultiplyAsync(req);
    }
    else
    {
        var req = new CalculationRequest { Number = num };
        foreach (var kv in vc.ToDictionary()) req.VectorClock.Add(kv.Key, kv.Value);
        return op == "cube" ? await client.CubeAsync(req) : await client.SquareAsync(req);
    }
}