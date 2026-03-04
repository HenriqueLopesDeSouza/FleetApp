using FleetApp.Api.Composition;
using FleetApp.Api.Endpoints;
using FleetApp.Api.Middleware;
using Serilog;
using System.Globalization;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("App", "FleetApp.Api")
    .WriteTo.File(
        path: "logs/fleetapp-.log",
        rollingInterval: RollingInterval.Day,
        outputTemplate:
        "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] TraceId={TraceId} {Message:lj}{NewLine}{Exception}",
        shared: true)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddFleetApp();

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.DefaultModelsExpandDepth(0);
    c.DefaultModelExpandDepth(0);
});

app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate =
        "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms (traceId={TraceId})";

    options.EnrichDiagnosticContext = (diag, ctx) =>
    {
        diag.Set("TraceId", ctx.TraceIdentifier);
        diag.Set("UserAgent", ctx.Request.Headers["User-Agent"].ToString());
    };
});

app.UseGlobalProblemDetails();

app.MapGet("/health", () => Results.Ok(new { status = "ok", timestampUtc = DateTime.UtcNow }))
    .WithName("Health")
    .WithSummary("Basic health endpoint")
    .Produces(StatusCodes.Status200OK)
    .WithOpenApi();

var apiVersion = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "unknown";
app.MapGet("/info", () => Results.Ok(new { app = "FleetApp.Api", version = apiVersion }))
    .WithName("Info")
    .WithSummary("Application metadata endpoint")
    .Produces(StatusCodes.Status200OK)
    .WithOpenApi();

app.MapVehicleEndpoints();

app.Run();

public partial class Program { }
