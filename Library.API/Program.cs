using FluentValidation;
using Library.API.Auth;
using Library.API.Data;
using Library.API.Data.Connections;
using Library.API.Endpoints.Internal;
using Microsoft.AspNetCore.Http.Json;

var builder = WebApplication.CreateBuilder(args);
 
builder.Configuration.AddJsonFile("appsettings.Local.json", true, true);

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
    options.SerializerOptions.IncludeFields = true;
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AnyOrigin", policyBuilder =>
    {
        policyBuilder.AllowAnyOrigin();
        policyBuilder.AllowAnyHeader();
        policyBuilder.AllowAnyMethod();
    });
});
// builder.Services.AddAuthentication(ApiKeySchemeConstants.SchemeName)
//     .AddScheme<ApiKeyAuthSchemeOptions, ApiKeyAuthHandler>(ApiKeySchemeConstants.SchemeName, _ => { });
// builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IDbConnectionFactory>(_ =>
    new SqliteConnectionFactory(
        builder.Configuration.GetValue<string>("Database:ConnectionString")!
    ));
builder.Services.AddSingleton<DatabaseInitializer>();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddEndpoints<Program>(builder.Configuration);

var app = builder.Build();

app.UseCors();
app.UseSwaggerUI();
app.UseSwagger();
// app.UseAuthorization();
app.UseEndpoints<Program>();

var databaseInitializer = app.Services.GetRequiredService<DatabaseInitializer>();
await databaseInitializer.InitializeAsync();


app.Run();