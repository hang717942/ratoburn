using Ratoburn.Shared;

var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/api/snapshot", () => Demo.Get());
app.MapGet("/api/stackers", () => StackerDemo.Get(DateTime.Now));
app.MapGet("/health", () => Results.Ok(new { status="ok", mode="DEMO" }));
app.Run();
