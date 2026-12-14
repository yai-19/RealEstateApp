using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using RealEstateApp.Core.Application.Dtos.Email;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Domain.Settings;

namespace RealEstateApp.Infrastructure.Shared.Services
{
    public class EmailService : IEmailService
    {
        private readonly MailSettings _settings;

        public EmailService(IOptions<MailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendAsync(EmailRequest request)
        {
            await EnviarAsync(request.To, request.Subject, request.Body);
        }

        public async Task EnviarAsync(string destinatario, string asunto, string cuerpoHtml)
        {
            var mensaje = new MimeMessage();
            var nombreRemitente = string.IsNullOrEmpty(_settings.DisplayName) ? "RealEstateApp" : _settings.DisplayName;
            var correoRemitente = string.IsNullOrEmpty(_settings.EmailFrom) ? _settings.SmtpUser : _settings.EmailFrom;

            mensaje.From.Add(new MailboxAddress(nombreRemitente, correoRemitente));
            mensaje.To.Add(MailboxAddress.Parse(destinatario));
            mensaje.Subject = asunto;

            var builder = new BodyBuilder { HtmlBody = cuerpoHtml };
            mensaje.Body = builder.ToMessageBody();

            try
            {
                using var cliente = new SmtpClient();
                cliente.ServerCertificateValidationCallback = (s, c, h, e) => true;
                await cliente.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, SecureSocketOptions.StartTls);
                await cliente.AuthenticateAsync(_settings.SmtpUser, _settings.SmtpPass);
                await cliente.SendAsync(mensaje);
                await cliente.DisconnectAsync(quit: true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmailService ERROR] No se pudo enviar el correo a {destinatario}. Ex: {ex.Message}");
            }
        }
    }
}