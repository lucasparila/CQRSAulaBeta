using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS.Infrastructure.Context
{
    public class ReadContext : DapperContext
    {
        public ReadContext(IConfiguration configuration) : base(configuration, "ReadDB")
        {
        }
    }
}
