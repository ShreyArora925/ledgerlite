using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using LedgerLite.Application.Abstractions;
using LedgerLite.Infrastructure.Persistence.Repositories;
using LedgerLite.Infrastructure.Persistence;




namespace LedgerLite.Infrastructure;

public static class DependencyInjection 
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("LedgerLite") ?? throw new InvalidOperationException("Connection string 'LedgerLite' is not found");

        services.AddDbContext<LedgerDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IAccountRepository, EfAccountRepository>();


        return services;
    }
}