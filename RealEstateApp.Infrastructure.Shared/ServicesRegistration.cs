using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstateApp.Core.Application.Interfaces;

namespace RealEstateApp.Infrastructure.Shared
{
    public static class ServicesRegistration
    {
        //extension method - decorator pattern
        public static void AddSharedLayerIoc(this IServiceCollection services, IConfiguration config)
        {
            #region Configurations
            #endregion

            #region Services IOC
            services.Configure<RealEstateApp.Core.Domain.Settings.MailSettings>(config.GetSection("MailSettings"));
            services.AddTransient<IEmailService, RealEstateApp.Infrastructure.Shared.Services.EmailService>();
            #endregion

        }

    }
}