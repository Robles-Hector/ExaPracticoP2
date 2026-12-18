using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;

namespace PrimeVideoApp.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly SmtpSettings _settings;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<SmtpSettings> settings, ILogger<SmtpEmailSender> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        if (string.IsNullOrWhiteSpace(_settings.UserName) || string.IsNullOrWhiteSpace(_settings.Password))
        {
            _logger.LogWarning("SMTP no configurado en user-secrets. Correo para {Email} con asunto '{Subject}' no fue enviado.", email, subject);
            return;
        }

        var wrappedHtml = BuildHtmlTemplate(subject, htmlMessage);

        using var message = new MailMessage
        {
            From = new MailAddress(
                string.IsNullOrWhiteSpace(_settings.FromEmail) ? _settings.UserName : _settings.FromEmail,
                _settings.FromName),
            Subject = subject,
            Body = wrappedHtml,
            IsBodyHtml = true
        };
        message.To.Add(email);

        using var client = new SmtpClient(_settings.Host, _settings.Port)
        {
            EnableSsl = _settings.EnableSsl,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(_settings.UserName, _settings.Password)
        };

        await client.SendMailAsync(message);
        _logger.LogInformation("Correo SMTP enviado correctamente a {Email}.", email);
    }

    private static string BuildHtmlTemplate(string subject, string innerHtml)
    {
        return $@"
<!DOCTYPE html>
<html lang=""es"">
<head>
    <meta charset=""utf-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
</head>
<body style=""margin:0;padding:0;background-color:#0f171e;font-family:'Segoe UI',Arial,sans-serif;color:#ffffff;"">
    <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#0f171e;padding:32px 16px;"">
        <tr>
            <td align=""center"">
                <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#1a242f;border-radius:10px;overflow:hidden;border:1px solid #2b3a4a;"">
                    <tr>
                        <td style=""background:linear-gradient(90deg,#00a8e1,#0073a8);padding:24px 32px;text-align:left;"">
                            <h1 style=""margin:0;font-size:22px;color:#ffffff;letter-spacing:0.5px;"">PrimeVideo Catalog</h1>
                            <p style=""margin:4px 0 0;font-size:13px;color:#e6f7ff;"">Universidad de las Fuerzas Armadas ESPE</p>
                        </td>
                    </tr>
                    <tr>
                        <td style=""padding:32px;color:#e2e8f0;font-size:15px;line-height:1.6;"">
                            <h2 style=""margin:0 0 16px;font-size:18px;color:#00a8e1;"">{WebUtility.HtmlEncode(subject)}</h2>
                            <div style=""background-color:#0f171e;border:1px solid #2b3a4a;border-radius:8px;padding:20px;color:#f1f5f9;"">
                                {innerHtml}
                            </div>
                            <p style=""margin:24px 0 0;font-size:12px;color:#94a3b8;"">
                                Si no solicitaste esta acción en PrimeVideo Catalog, puedes ignorar este mensaje de forma segura.
                            </p>
                        </td>
                    </tr>
                    <tr>
                        <td style=""background-color:#111923;padding:16px 32px;text-align:center;font-size:12px;color:#64748b;"">
                            &copy; {DateTime.UtcNow.Year} PrimeVideoApp &mdash; ASP.NET Core MVC &amp; Identity
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";
    }
}
