using CQRS.Domain.DTOs;
using CQRS.Infrastructure.Context;
using Dapper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace CQRS.Application.Handlers
{
    public class GetAllProductsHandler
    {
        private readonly ReadContext _context;

        public GetAllProductsHandler (ReadContext context) => _context = context;

        public async Task <List<ProductDTO>> GetAllproducts()
        {
            var sql = @"SELECT Name, Price
                        FROM Products";
            using (var connection = _context.CreateConnection())
            {
                var product = await connection.QueryAsync<ProductDTO>(sql);
                return product.ToList();
            }
        }
    }
}
