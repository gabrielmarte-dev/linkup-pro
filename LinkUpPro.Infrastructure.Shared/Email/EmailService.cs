using System.Net;
using System.Reflection;
using LinkUpPro.Core.Application.Interfaces;

namespace LinkUpPro.Infrastructure.Shared.Email
{
    public class EmailService : IEmailService
    {
        private readonly IEmailSender _emailSender;

        public EmailService(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public async Task SendActivationEmailAsync(string email, string name, string activationUrl)
        {
            var template = LoadTemplate("ActivationEmailTemplate.html");
            var bodyHtml = template
                .Replace("{Name}", WebUtility.HtmlEncode(name))
                .Replace("{ActivationUrl}", activationUrl);

            await _emailSender.SendEmailAsync(email, "Activa tu cuenta de LinkUp Pro", bodyHtml);
        }

        public async Task SendResetPasswordEmailAsync(string email, string name, string resetUrl)
        {
            var template = LoadTemplate("ResetPasswordEmailTemplate.html");
            var bodyHtml = template
                .Replace("{Name}", WebUtility.HtmlEncode(name))
                .Replace("{ResetUrl}", resetUrl);

            await _emailSender.SendEmailAsync(email, "Restablece tu contraseña de LinkUp Pro", bodyHtml);
        }

        public async Task SendActivationResendEmailAsync(string email, string name, string activationUrl)
        {
            var template = LoadTemplate("ActivationEmailTemplate.html");
            var bodyHtml = template
                .Replace("{Name}", WebUtility.HtmlEncode(name))
                .Replace("{ActivationUrl}", activationUrl);

            await _emailSender.SendEmailAsync(email, "Reenvío de enlace de activación - LinkUp Pro", bodyHtml);
        }

        private string LoadTemplate(string templateName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourcePath = $"LinkUpPro.Infrastructure.Shared.Email.Templates.{templateName}";
            
            using (var stream = assembly.GetManifestResourceStream(resourcePath))
            {
                if (stream == null)
                {
                    throw new FileNotFoundException($"No se pudo encontrar la plantilla embebida: '{resourcePath}'");
                }

                using (var reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }
    }
}
