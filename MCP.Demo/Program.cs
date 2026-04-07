using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

// Create an application. Use dependency injection and the services collection.
var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(consoleLogOptions =>
{
    // Configure all logs to go to stderr
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly(); // McpServerToolType
await builder.Build().RunAsync();

// Class with 'tools.'
[McpServerToolType]
public class Tools(ILogger<Tools> logger)
{
    [McpServerTool, Description("Echoes the message back to the client.")]
    public static string Echo(string message) => $"Hello {message}";

    [McpServerTool(Name="Fibonacci"), Description("Gets the first N Fibonacci numbers.")]
    public Dictionary<int, int> GetFibonacciNumbers(int count)
    {
        logger.LogInformation("Calculating Fibonacci numbers up to count {count}.", count);

        var d = new Dictionary<int, int>();
        if (count <= 0) return d;
        int a = 0, b = 1;

        d[1] = a;
        if (count == 1) return d;
        d[2] = b;

        for (int i = 3; i <= count; i++)
        {
            int next = a + b;
            d[i] = next;
            a = b;
            b = next;
        }

        return d;
    }
}