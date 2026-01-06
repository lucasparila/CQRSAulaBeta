using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS.Application.Commands
{
    public class CreateProductCommand
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
