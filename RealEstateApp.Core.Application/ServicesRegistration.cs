using Microsoft.Extensions.DependencyInjection;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.Interfaces.Services;
using RealEstateApp.Core.Application.Services;
using System.Reflection;

namespace RealEstateApp.Core.Application
{

    public static class ServicesRegistration
    {
        public static void AddApplicationLayerIoc(this IServiceCollection services)
        {
            #region Services IOC
            services.AddScoped<IPropiedadService, PropiedadService>();
            services.AddScoped<ITipoPropiedadService, TipoPropiedadService>();
            services.AddScoped<ITipoVentaService, TipoVentaService>();
            services.AddScoped<MejoraService>();
            services.AddScoped<RealEstateApp.Core.Application.Interfaces.IMejoraService>(sp => sp.GetRequiredService<MejoraService>());
            services.AddScoped<RealEstateApp.Core.Application.Interfaces.Services.IMejoraService>(sp => sp.GetRequiredService<MejoraService>());
            services.AddTransient<IPropiedadFavoritaService, PropiedadFavoritaService>();
            services.AddTransient<IMensajeService, MensajeService>();
            services.AddTransient<Interfaces.Services.IOfertaService, OfertaService>();
            services.AddScoped<Interfaces.Services.IMejoraService, MejoraService>();
            services.AddScoped<Interfaces.Services.IOfertaService, OfertaService>();
            #endregion

            #region AutoMapper
            services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
            #endregion
        }
    }
}