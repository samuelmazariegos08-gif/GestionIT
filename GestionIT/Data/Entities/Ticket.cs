namespace GestionIT.Data.Entities;

public class Ticket
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public TicketPrioridad Prioridad { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? UltimaActividad { get; set; }
    public int EstadoAuditoria { get; set; } = 1;
    public TicketEstado EstadoAtencion { get; set; } = TicketEstado.EnEspera;
    public string? ComentarioEstado { get; set; }

    public int SolicitanteId { get; set; }
    public Persona? Solicitante { get; set; }

    public int? SupervisorAsignadoId { get; set; }
    public Persona? SupervisorAsignado { get; set; }

    public ICollection<MensajeTicket> Mensajes { get; set; } = new List<MensajeTicket>();
    public ICollection<AdjuntoTicket> Adjuntos { get; set; } = new List<AdjuntoTicket>();
}

public enum TicketPrioridad
{
    Programable = 0,
    Moderado = 1,
    Urgente = 2
}

public enum TicketEstado
{
    EnEspera = 0,
    EnProceso = 1,
    Reparado = 2
}
