using CQRS.Application.Commands;
using CQRS.Infrastructure.Context;
using Dapper;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace CQRS.Application.Handlers
{
    public class CreateProductHandler
    {
        private readonly WriterContext _writerContext;
        private readonly ReadContext _readContext;
        private readonly IConnectionFactory _connectionFactory;

        public CreateProductHandler(WriterContext writerContext, ReadContext readContext, IConnectionFactory _connection)
        {
            _writerContext = writerContext;
            _readContext = readContext;
            _connectionFactory = _connection;

        }
        
        public async Task<int> Handle(CreateProductCommand command)
        {
            var sql = @"INSERT INTO Products (Name, Price)
                        VALUES  (@Name, @Price);
                        SELECT CAST (SCOPE_IDENTITY() AS int)";

            using var connection = _writerContext.CreateConnection();
            var id = await connection.QuerySingleAsync<int>(sql, new { command.Name, command.Price });

            await RabbitPublish(command);

            return id;
        }

        public async Task RabbitPublish(CreateProductCommand command)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();
            await channel.QueueDeclareAsync(
                queue: "Product",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null
                );

            var message = JsonSerializer.Serialize(command);
            var messageBody = Encoding.UTF8.GetBytes(message);

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: "Product",
                body: messageBody
                );

            Console.WriteLine($" [x] Sent {message}");
        }
    }
}
