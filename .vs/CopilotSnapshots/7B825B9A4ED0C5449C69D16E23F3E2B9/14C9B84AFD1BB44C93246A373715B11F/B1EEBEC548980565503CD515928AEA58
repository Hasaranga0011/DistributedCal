using Grpc.Net.Client;
using Shared;
using DistCalc.Protos;

var clientVC = new VectorClock("C1");
var channel = GrpcChannel.ForAddress("http://localhost:5101");
var client = new Calculator.CalculatorClient(channel);

while (true)
{
    Console.Write("Number: ");
    var text = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(text)) break;
    var num = double.Parse(text);

    clientVC.Tick();
    var before = clientVC.Clone();

    var req = new CalculationRequest { Number = num };
    foreach (var kv in clientVC.ToDictionary()) req.VectorClock.Add(kv.Key, kv.Value);

    var resp = await client.SquareAsync(req);

    if (resp.IsSuccess)
    {
        clientVC.Merge(resp.VectorClock);
        Console.WriteLine($"OK -> result={resp.Result}, client clock={clientVC}");
    }
    else
    {
        // rollback client to BEFORE snapshot and optionally retry
        clientVC.Rollback(before);
        Console.WriteLine($"Server failed: {resp.ErrorMessage}. Client rolled back to {clientVC}");
        // optional: retry logic (simple example)
        // await Task.Delay(500);
        // retry by repeating request with current clientVC
    }
}
