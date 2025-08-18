using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Core
{
    public static class DefaultConfigurations
    {
        public static IConfiguration StaticConfiguration { get; private set; }
        public static void SetStaticConfiguration(this IConfiguration configuration)
        {
            StaticConfiguration = configuration;
        }

    }
}
