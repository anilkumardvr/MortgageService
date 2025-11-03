using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MortgageService.Application;

namespace MortgageService.Infrastructure;

public static class InfrastructureRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connectionString)
    {
        services.AddDbContext<MortgageDbContext>(o => o.UseSqlServer(connectionString));
        services.AddScoped<IMortgageRepository, EfMortgageRepository>();
        return services;
    }
}
