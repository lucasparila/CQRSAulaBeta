using CQRS.Application.Commands;
using CQRS.Infrastructure.Context;
using Dapper;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;


namespace CQRS.Application.Events
{
    public class ReceiveEvent 
    {
        private readonly ReadContext _readContext;
        private readonly IConnectionFactory _connectionFactory;

        public ReceiveEvent(ReadContext readContext, IConnectionFactory connectionFactory)
        {
            _readContext = readContext;
            _connectionFactory = connectionFactory;
        }

        public async Task ReceiveProductAsync(CancellationToken stoppingToken)
        {
            var connection = await _connectionFactory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync();
            await channel.QueueDeclareAsync(
                queue: "Product",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null
                );

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var product = JsonSerializer.Deserialize<CreateProductCommand>(message);
                await SaveProdcutToReadAsync(product);
                await channel.BasicAckAsync(ea.DeliveryTag, false);
            };
            await channel.BasicConsumeAsync("Product", autoAck: false, consumer: consumer);
            await Task.Delay(Timeout.Infinite, stoppingToken);

        }
        private async Task SaveProdcutToReadAsync(CreateProductCommand command)
        {
            var sql = @"INSERT INTO Products (Name, Price)
                        VALUES  (@Name, @Price);";

            using var connection = _readContext.CreateConnection();
            await connection.ExecuteAsync(sql, new { command.Name, command.Price });
        }

    }
}
