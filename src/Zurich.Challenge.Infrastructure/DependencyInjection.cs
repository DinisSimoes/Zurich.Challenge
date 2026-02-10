using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Zurich.Challenge.Application.Interfaces.Repositories;
using Zurich.Challenge.Infrastructure.Persistence.Context;
using Zurich.Challenge.Infrastructure.Persistence.Repositories;

namespace Zurich.Challenge.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(
                    config.GetConnectionString("Default")));

            services.AddScoped<IInsuranceRepository,
                InsuranceRepository>();

            return services;
        }
    }
}
