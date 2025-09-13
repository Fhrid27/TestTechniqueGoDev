using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TestCoptis.Application.Interfaces.Repositories;
using TestCoptis.Infrastructure.Configuration;
using TestCoptis.Infrastructure.Repositories;

namespace TestCoptis.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<AppDbContext>());

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<ISubstanceRepository, SubstanceRepository>();
            services.AddScoped<IRawMaterialRepository, RawMaterialRepository>();
            services.AddScoped<IPriceRepository, PriceRepository>();
            services.AddScoped<IFormulaRepository, FormulaRepository>();
            services.AddScoped<IFormulaRawMaterialRepository, FormulaRawMaterialRepository>();
            services.AddScoped<IRawMaterialSubstanceRepository, RawMaterialSubstanceRepository>();

            return services;
        }

        public static IServiceCollection AddMassImportConfiguration(this IServiceCollection services,
        IConfiguration configuration)
        {
            services.Configure<MassImportConfiguration>(configuration.GetSection("MassImport"));
            return services;
        }
    }
}
