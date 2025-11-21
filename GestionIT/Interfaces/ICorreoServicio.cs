namespace GestionIT.Interfaces;

public interface ICorreoServicio
{
    Task EnviarNotificacionTicketAsync(string asunto, string cuerpo, IEnumerable<string> destinatarios, CancellationToken cancellationToken = default);
}
