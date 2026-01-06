using CQRS.Application.Events;
using CQRS.Application.Handlers;
using CQRS.Infrastructure.Context;
using Microsoft.AspNetCore.Components.Web;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSingleton<WriterContext>();
builder.Services.AddSingleton<ReadContext>();
builder.Services.AddSingleton<IConnectionFactory>(sp => new ConnectionFactory { HostName = "localhost" });
builder.Services.AddSingleton<CreateProductHandler>();
builder.Services.AddSingleton<GetProductByIdHandler>();
builder.Services.AddSingleton<GetAllProductsHandler>();
builder.Services.AddSingleton<ReceiveEvent>();

var app = builder.Build();

var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
var receiver = app.Services.GetRequiredService<ReceiveEvent>();

lifetime.ApplicationStarted.Register(() =>
{
    _ = receiver.ReceiveProductAsync(CancellationToken.None);
});
// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
