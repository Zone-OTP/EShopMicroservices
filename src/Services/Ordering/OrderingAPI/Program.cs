using Ordering.Application;
using Ordering.Infrastructure;
using Ordering.Infrastructure.Exctensions;
using OrderingAPI;

var builder = WebApplication.CreateBuilder(args);

//config services

builder.Services
    .AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration)
    .AddApiServices(builder.Configuration);




var app = builder.Build();

//config pipeline
if (app.Environment.IsDevelopment()) 
{

    await app.InitialiseDatabaseAsync();

}
app.Run();
