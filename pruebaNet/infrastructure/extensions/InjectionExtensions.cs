using infrastructure.persistences.Contexts;
using infrastructure.persistences.Interfaces;
using infrastructure.persistences.Repositories;
using Infrastructure.Persistences.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace infrastructure.extensions
{
    public static class InjectionExtensions
    {
        public static IServiceCollection AddInjectioninfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var assembly = typeof(DatabaseContext).Assembly.FullName;

            services.AddDbContext<DatabaseContext>(
                options => options.UseSqlServer(
                    configuration.GetConnectionString("DatabaseConnection"),
                    b => b.MigrationsAssembly(assembly)
                    ), ServiceLifetime.Transient
                );
            services.AddTransient<IUnitOfWork, IUnitOfWork>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(IGenericRepository<>));

            return services;
        }
    }
}
