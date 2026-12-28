using FluentValidation;
using LedgerLite.Application.Accounts;
using Microsoft.Extensions.DependencyInjection;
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
            services.AddValidatorsFromAssemblyContaining<OpenAccountRequestValidator>();
            return services;
        } 
    }
}
