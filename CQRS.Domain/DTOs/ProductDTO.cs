using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS.Domain.DTOs
{
    public class ProductDTO
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
