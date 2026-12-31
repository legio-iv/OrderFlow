using Microsoft.Extensions.Logging.Console;
using OrderFlow.DependencySimulator.WebAPI.ApiEndpointsExtensions;

var builder = WebApplication.CreateBuilder(args);

// =============
// ===Logging ===
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(options => {
    options.IncludeScopes = false;
    options.SingleLine = true;
    options.ColorBehavior = LoggerColorBehavior.Enabled;
    options.TimestampFormat = "HH:mm:ss.fff";
});
// =============

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapSimulatorEndpoints(app.Logger);

app.Run();
