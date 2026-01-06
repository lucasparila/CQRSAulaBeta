using CQRS.Domain.DTOs;
using CQRS.Infrastructure.Context;
using Dapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS.Application.Handlers
{
    public class GetProductByIdHandler
    {
        private readonly ReadContext _context;

        public GetProductByIdHandler(ReadContext context) => _context = context;

        public async Task<ProductDTO> Handle(int id)
        {
            var query = @"SELECT Name, Price
                          FROM Products WHERE  Id = @Id";

            using (var connection = _context.CreateConnection())
            {
                var product = await connection.QuerySingleOrDefaultAsync<ProductDTO>(query, new {id});
                return product;
            }
        }
    }
}
