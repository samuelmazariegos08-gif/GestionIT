using GestionIT.Data.Entities;
using GestionIT.Model;

namespace GestionIT.Interfaces;

public interface ITicketServicio
{
    Task<TicketDto> CrearAsync(TicketCrearDto dto, CancellationToken cancellationToken = default);
    Task<TicketDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TicketColaItemDto>> ObtenerColaAsync(TicketPrioridad prioridad, CancellationToken cancellationToken = default);
    Task<TicketDto?> ActualizarAuditoriaAsync(TicketActualizarAuditoriaDto dto, CancellationToken cancellationToken = default);
    Task<TicketDto?> ActualizarAsignacionAsync(TicketActualizarAsignacionDto dto, CancellationToken cancellationToken = default);
    Task<TicketDto?> ActualizarEstadoAtencionAsync(TicketActualizarEstadoAtencionDto dto, CancellationToken cancellationToken = default);
    Task<TicketDto?> TomarSiguienteAsync(TicketTomarSiguienteDto dto, CancellationToken cancellationToken = default);
    Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default);
}
