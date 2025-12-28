using Micro.M1.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDataServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/x", (AppDbContext context) =>
{
    var products = context.Products
        .AsNoTracking()
        .Include(x=> x.Options)
        .Select(x=> new
        {
            x.Id,
            x.Name,
            x.Price,
            Options = x.Options.Select(x=> new
            {
                x.Type,
                x.Value
            })
        })
        .ToList();
    return Results.Ok(products);
});

app.Run();

