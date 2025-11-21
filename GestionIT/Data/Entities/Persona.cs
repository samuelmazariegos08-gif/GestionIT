namespace GestionIT.Data.Entities;

public class Persona
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string? Password { get; set; }
    public RolPersona Rol { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public int Estado { get; set; } = 1;

    public ICollection<Ticket> TicketsSolicitados { get; set; } = new List<Ticket>();
    public ICollection<Ticket> TicketsAsignados { get; set; } = new List<Ticket>();
    public ICollection<MensajeTicket> Mensajes { get; set; } = new List<MensajeTicket>();
}

public enum RolPersona
{
    Administrador = 1,
    Supervisor = 2,
    Usuario = 3
}
