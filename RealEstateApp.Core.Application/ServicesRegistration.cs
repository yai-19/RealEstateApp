using Microsoft.Extensions.DependencyInjection;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.Services;
using System.Reflection;

namespace RealEstateApp.Core.Application
{

    public static class ServicesRegistration
    {
        public static void AddApplicationLayerIoc(this IServiceCollection services)
        {
            #region Services IOC
            //services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IPropiedadService, PropiedadService>();
            services.AddScoped<ITipoPropiedadService, TipoPropiedadService>();
            services.AddScoped<ITipoVentaService, TipoVentaService>();
            services.AddScoped<IMejoraService, MejoraService>();
            #endregion

            #region AutoMapper
            services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
            #endregion
        }
    }
}