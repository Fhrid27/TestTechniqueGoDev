using Microsoft.Extensions.DependencyInjection;
using TestCoptis.Application.Interfaces.Services;
using TestCoptis.Application.Services;

namespace TestCoptis.Application
{
    public static class ServiceRegistration
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericService<>), typeof(GenericService<>));
            services.AddScoped<IFormulaService, FormulaService>();
            services.AddScoped<IRawMaterialService, RawMaterialService>();
            services.AddScoped<ISubstanceService, SubstanceService>();
            services.AddScoped<IPriceService, PriceService>();
            services.AddScoped<IFormulaRawMaterialService, FormulaRawMaterialService>();
            services.AddScoped<IRawMaterialSubstanceService, RawMaterialSubstanceService>();
        }
    }
}
