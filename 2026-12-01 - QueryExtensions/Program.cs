using QueryExtensions;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSerilog();
var app = builder.Build();

app.MapQuery("/",
    (SearchRequest request, ILogger<Program> logger) =>
    {
        logger.LogDebug("Executing search query {@Query}", request);
        logger.LogInformation("Searching for {Search}", request.SearchText);
        return TypedResults.Ok(request);
    });

await app.RunAsync();