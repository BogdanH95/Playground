var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var example = () => "hello";

app.MapGet("/", () => "Hello World!");

app.MapGet("/weather", (ILogger<Program> logger) =>
{
    

});

app.Run();