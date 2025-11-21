namespace GestionIT.Model;

public record MensajeTicketDto(
    int Id,
    int TicketId,
    PersonaDto Autor,
    string Contenido,
    DateTime FechaCreacion);

public record MensajeTicketCrearDto(
    int TicketId,
    int AutorId,
    string Contenido);
