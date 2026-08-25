using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// The money shot for the demo: run this on the host, then run it in the
// container. Same code, same command, provably different machine.
app.MapGet("/whoami", () => new
{
    machine = Environment.MachineName,
    os = RuntimeInformation.OSDescription,
    arch = RuntimeInformation.ProcessArchitecture.ToString(),
    dotnet = RuntimeInformation.FrameworkDescription,
    user = Environment.UserName,
    inContainer = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true"
                  || File.Exists("/.dockerenv"),
    cwd = Environment.CurrentDirectory
});

var talks = new List<Talk>
{
    new("Dev Containers in 15 Minutes", "Duane", 15),
    new("Everything I Know About YAML", "Anonymous", 90)
};

app.MapGet("/talks", () => talks);

app.MapPost("/talks", (Talk talk) =>
{
    talks.Add(talk);
    return Results.Created($"/talks/{talks.Count - 1}", talk);
});

app.MapGet("/", () => Results.Redirect("/whoami"));

app.Run();

record Talk(string Title, string Speaker, int Minutes);
