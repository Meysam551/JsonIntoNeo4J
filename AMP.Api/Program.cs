
using AMP.Domain.Contracts;  
using AMP.Domain.Persistence;     
using AMP.Intrustructure;      
using MediatR;      
using Neo4j.Driver;  


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddOpenApi();

// Registers all MediatR handlers in the specified assembly (here, your Application layer)
// This lets your app handle commands, queries, and notifications using MediatR
builder.Services.AddMediatR(typeof(AMP.Application.Events.CreateEventCommandHandler).Assembly);

// Connection settings for Neo4j database
var uri = "neo4j://localhost:7687";
var user = "neo4j";
var password = "1qaz!QAZ";
var databaseName = "AmpEventDB";

// This driver manages database connections
builder.Services.AddSingleton<IDriver>(_ =>
    GraphDatabase.Driver(uri, AuthTokens.Basic(user, password)));

// Register your repository 
builder.Services.AddScoped<IAmpEventRepository, AmpEventRepository>();

//Check database is exists
builder.Services.AddSingleton(
    new Neo4jInitializer(GraphDatabase.Driver(uri, AuthTokens.Basic(user, password)), databaseName)
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
