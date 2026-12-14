using RealEstateApp.Core.Application.Dtos.Email;

namespace RealEstateApp.Core.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendAsync(EmailRequest request);
        Task EnviarAsync(string destinatario, string asunto, string cuerpoHtml);
    }
}
