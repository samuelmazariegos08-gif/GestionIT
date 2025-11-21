namespace GestionIT.Model;

public record AdjuntoTicketDto(
    int Id,
    int TicketId,
    string NombreArchivo,
    string UrlArchivo,
    DateTime FechaCreacion,
    PersonaDto? SubidoPor);

public record AdjuntoTicketCrearDto(
    string NombreArchivo,
    string UrlArchivo,
    int? SubidoPorId);
