using OrderFlow.DependencySimulator.WebAPI.ApiEndpointsExtensions;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapSimulatorEndpoints();

app.Run();
