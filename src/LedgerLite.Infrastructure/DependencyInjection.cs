using LedgerLite.Application.Abstractions;
using LedgerLite.Infrastructure.Persistence;
using LedgerLite.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LedgerLite.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("LedgerSource")
            ?? throw new InvalidOperationException("Connection string 'LedgerSource' is missing.");

        services.AddDbContext<LedgerDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IAccountRepository, EfAccountRepository>();

        return services;
    }
}