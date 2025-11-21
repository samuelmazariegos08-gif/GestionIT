using System.Net;
using System.Net.Mail;
using GestionIT.Interfaces;
using GestionIT.Options;
using Microsoft.Extensions.Options;

namespace GestionIT.Service;

public class CorreoServicio : ICorreoServicio
{
    private readonly CorreoOptions _options;

    public CorreoServicio(IOptions<CorreoOptions> options)
    {
        _options = options.Value;
    }

    public async Task EnviarNotificacionTicketAsync(string asunto, string cuerpo, IEnumerable<string> destinatarios, CancellationToken cancellationToken = default)
    {
        if (!_options.Habilitado)
        {
            return;
        }

        var correos = destinatarios
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (!correos.Any() || string.IsNullOrWhiteSpace(_options.Host) || string.IsNullOrWhiteSpace(_options.Remitente))
        {
            return;
        }

        using var mensaje = new MailMessage
        {
            From = new MailAddress(_options.Remitente),
            Subject = asunto,
            Body = cuerpo,
            IsBodyHtml = false
        };

        foreach (var correo in correos)
        {
            mensaje.To.Add(correo);
        }

        using var cliente = new SmtpClient(_options.Host, _options.Puerto)
        {
            EnableSsl = _options.UsaSsl
        };

        if (!string.IsNullOrWhiteSpace(_options.Usuario))
        {
            cliente.Credentials = new NetworkCredential(_options.Usuario, _options.Contrasena);
        }

        await cliente.SendMailAsync(mensaje);
    }
}
