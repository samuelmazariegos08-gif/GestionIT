namespace GestionIT.Data.Entities;

public class AdjuntoTicket
{
    public int Id { get; set; }

    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public string NombreArchivo { get; set; } = string.Empty;
    public string UrlArchivo { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public int? SubidoPorId { get; set; }
    public Persona? SubidoPor { get; set; }
}
