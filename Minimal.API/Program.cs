using System.Text;
using Microsoft.AspNetCore.Mvc;
using Minimal.API;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    ApplicationName = "Jojo's Adventures",
    Args = [],
    ContentRootPath = "./wwwroot",
    EnvironmentName = "Thanos"
});

//Service registration

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<PeopleService>();
builder.Services.AddSingleton<GuidGenerator>();
builder.Services.AddControllers();

var app = builder.Build();
//Middleware registration- Request pipeline
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.MapGet("get-example", () => "hello from GET");
app.MapPost("post-example", () => "hello from POST");

app.MapGet("ok-object", () => Results.Ok(new
{
    Name = "Bogdan Halmaghi"
}));

app.MapGet("slow-request", () =>
{
    Task.Delay(2000).Wait();
    return Results.Ok(new
    {
        Name = "Bogdan Halmaghi"
    });
});

app.MapGet("get", () => "This is a GET");
app.MapPost("post", () => "This is a POST");
app.MapPut("put", () => "This is a PUT");
app.MapDelete("delete", () => "This is a DELETE");

app.MapMethods("options-or-head", new[] { "HEAD", "OPTIONS" },
    () => "Hello from either OPTION or HEAD");

app.MapMethods("trace", new[] { "TRACE" },
    () => "Hello from either trace");

var handler = () => "Hello from a handler";
app.MapGet("handler", handler);

app.MapGet("fromClass", Example.SomeMethod);

app.MapGet("get-params/{age:int}", (int age) => $"Age provided was {age}");

app.MapGet("cars/{carId:regex(^[a-z0-9]+$)}", (string carId) => { return $"Car id was:  {carId}"; });
app.MapGet("books/{isbn:length(13)}", (string isbn) => { return $"book is:  {isbn}"; });


app.MapGet("people/search", (string? searchTerm, PeopleService srv) =>
{
    if (searchTerm == null)
    {
        return Results.NoContent();
    }

    var people = srv.Search(searchTerm);
    return Results.Ok(people);
});

app.MapGet("mix/{routeParam}", (
    [FromRoute] string routeParam,
    [FromQuery(Name = "q")] int queryParam,
    [FromServices] GuidGenerator generator,
    [FromHeader(Name = "Accept-Encoding")] string encoding) =>
{
    return $"params: {routeParam}, {queryParam}, {generator.Generate()} {encoding}";
});

app.MapPost("people", (Person person) => Results.Ok(person));

app.MapGet("http-context", async context => { await context.Response.WriteAsync("Hello from http-context"); });

app.MapGet("map-point", (MapPoint point) => { return Results.Ok(point); });

app.MapPost("map-point", (MapPoint point) => { return Results.Ok(point); });

#region return types

app.MapGet("simple-string", () => "Hello World");
app.MapGet("json-raw-obj", () => new { Message = "Hello World" });
app.MapGet("ok-obj", () => Results.Ok(new { Message = "Hello World" }));
app.MapGet("json-obj", () => Results.Json(new { Message = "Hello World" }));
app.MapGet("text-string", () => Results.Text("Hello World"));

app.MapGet("stream-result", () =>
{
    var memoryStream = new MemoryStream();
    var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
    
    streamWriter.Write("Hello world");
    streamWriter.Flush();
    memoryStream.Seek(0, SeekOrigin.Begin);
    
    return Results.Stream(memoryStream);
});

app.MapGet("redirect", () => Results.Redirect("https://google.com"));
app.MapGet("download", () => Results.File("./myfile.txt"));

app.MapGet("logging", (ILogger<Program> logger) =>
{
    logger.LogDebug(" Hello from endpoint");
});
#endregion

//Middleware Registration ends here
app.Run();

public class GuidGenerator
{
    public Guid Generate()
    {
        return Guid.NewGuid();
    }
}