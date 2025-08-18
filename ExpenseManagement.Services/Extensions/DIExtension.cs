using ExpenseManagement.Services.Expenses;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Services.Extensions
{
    public static class DIExtension
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IExpenseService, ExpenseService>();
            return services;
        }
    }
}
