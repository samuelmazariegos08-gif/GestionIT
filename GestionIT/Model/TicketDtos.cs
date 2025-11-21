using GestionIT.Data.Entities;

namespace GestionIT.Model;

public record TicketCrearDto(
    string Titulo,
    string Descripcion,
    TicketPrioridad Prioridad,
    int SolicitanteId,
    IReadOnlyCollection<AdjuntoTicketCrearDto>? Adjuntos = null);

public record TicketActualizarAsignacionDto(int TicketId, int SupervisorId);

public record TicketActualizarAuditoriaDto(int TicketId, int EstadoAuditoria);

public record TicketActualizarEstadoAtencionDto(int TicketId, TicketEstado EstadoAtencion, string? ComentarioEstado);

public record TicketTomarSiguienteDto(TicketPrioridad Prioridad, int SupervisorId);

public record TicketDto(
    int Id,
    string Titulo,
    string Descripcion,
    TicketPrioridad Prioridad,
    DateTime FechaCreacion,
    DateTime? UltimaActividad,
    int EstadoAuditoria,
    TicketEstado EstadoAtencion,
    string? ComentarioEstado,
    PersonaDto Solicitante,
    PersonaDto? SupervisorAsignado,
    IReadOnlyCollection<MensajeTicketDto> Mensajes,
    IReadOnlyCollection<AdjuntoTicketDto> Adjuntos);

public record TicketColaItemDto(
    int Id,
    string Titulo,
    DateTime FechaCreacion,
    TicketPrioridad Prioridad,
    TicketEstado EstadoAtencion,
    PersonaDto Solicitante,
    int EstadoAuditoria);
