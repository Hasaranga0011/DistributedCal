using CalculatorServer.Services;
using Shared;

var builder = WebApplication.CreateBuilder(args);

// assign a unique node ID per server (e.g. S1, S2…)
var nodeId = Environment.GetEnvironmentVariable("NODE_ID") ?? "S1";

// register shared VectorClock
builder.Services.AddSingleton(new VectorClock(nodeId));

// add gRPC
builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<CalculatorService>();
app.MapGet("/", () => "Calculator gRPC Server running");

app.Run();
