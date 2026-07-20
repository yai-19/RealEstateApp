using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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
            services.AddTransient<RealEstateApp.Core.Application.Interfaces.Services.IEmailService, RealEstateApp.Infrastructure.Shared.Services.EmailService>();
            #endregion

        }

    }
}