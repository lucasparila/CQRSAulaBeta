using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS.Infrastructure.Context
{
    public class WriterContext : DapperContext
    {
        public WriterContext(IConfiguration configuration) : base(configuration, "WriterDB")
        {
        }
    }
}
