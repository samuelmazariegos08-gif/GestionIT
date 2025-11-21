namespace GestionIT.Data.Entities;

public class MensajeTicket
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public int AutorId { get; set; }
    public Persona? Autor { get; set; }

    public string Contenido { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
