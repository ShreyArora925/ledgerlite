using Microsoft.Extensions.DependencyInjection;
using LedgerLite.Application.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace LedgerLite.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<AccountService>();
            services.AddScoped<TransferService>();

            return services;
        } 
    }
}
