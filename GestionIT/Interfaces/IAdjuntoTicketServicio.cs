using GestionIT.Model;

namespace GestionIT.Interfaces;

public interface IAdjuntoTicketServicio
{
    Task<AdjuntoTicketDto> AgregarAdjuntoAsync(int ticketId, AdjuntoTicketCrearDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AdjuntoTicketDto>> ObtenerAdjuntosAsync(int ticketId, CancellationToken cancellationToken = default);
}
