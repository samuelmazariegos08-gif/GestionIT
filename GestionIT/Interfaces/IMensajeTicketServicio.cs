using GestionIT.Model;

namespace GestionIT.Interfaces;

public interface IMensajeTicketServicio
{
    Task<MensajeTicketDto> AgregarMensajeAsync(MensajeTicketCrearDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<MensajeTicketDto>> ObtenerMensajesAsync(int ticketId, CancellationToken cancellationToken = default);
}
