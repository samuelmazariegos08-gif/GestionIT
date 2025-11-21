using AutoMapper;
using AutoMapper.QueryableExtensions;
using GestionIT.Data;
using GestionIT.Data.Entities;
using GestionIT.Interfaces;
using GestionIT.Model;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Service;

public class TicketServicio : ITicketServicio
{
    private readonly DGDbContext _contexto;
    private readonly IMapper _mapper;
    private readonly ICorreoServicio _correoServicio;
    private static readonly SemaphoreSlim BloqueoAsignacion = new(1, 1);

    public TicketServicio(DGDbContext contexto, IMapper mapper, ICorreoServicio correoServicio)
    {
        _contexto = contexto;
        _mapper = mapper;
        _correoServicio = correoServicio;
    }

    public async Task<TicketDto> CrearAsync(TicketCrearDto dto, CancellationToken cancellationToken = default)
    {
        var solicitante = await AsegurarPersonaExisteAsync(dto.SolicitanteId, cancellationToken);

        var ticket = new Ticket
        {
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            Prioridad = dto.Prioridad,
            FechaCreacion = DateTime.UtcNow,
            EstadoAuditoria = 1,
            SolicitanteId = solicitante.Id,
            UltimaActividad = DateTime.UtcNow,
            EstadoAtencion = TicketEstado.EnEspera
        };

        if (dto.Adjuntos is { Count: > 0 })
        {
            foreach (var adjunto in dto.Adjuntos)
            {
                if (adjunto.SubidoPorId.HasValue)
                {
                    await AsegurarPersonaExisteAsync(adjunto.SubidoPorId.Value, cancellationToken);
                }

                ticket.Adjuntos.Add(new AdjuntoTicket
                {
                    NombreArchivo = adjunto.NombreArchivo,
                    UrlArchivo = adjunto.UrlArchivo,
                    FechaCreacion = DateTime.UtcNow,
                    SubidoPorId = adjunto.SubidoPorId
                });
            }
        }

        _contexto.Tickets.Add(ticket);
        await _contexto.SaveChangesAsync(cancellationToken);

        await _contexto.Entry(ticket).Reference(t => t.Solicitante).LoadAsync(cancellationToken);
        await _contexto.Entry(ticket).Collection(t => t.Adjuntos).LoadAsync(cancellationToken);

        await NotificarTicketCreadoAsync(ticket, cancellationToken);

        return _mapper.Map<TicketDto>(ticket);
    }

    public async Task<TicketDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var ticket = await _contexto.Tickets
            .AsNoTracking()
            .Include(t => t.Solicitante)
            .Include(t => t.SupervisorAsignado)
            .Include(t => t.Mensajes)
                .ThenInclude(m => m.Autor)
            .Include(t => t.Adjuntos)
                .ThenInclude(a => a.SubidoPor)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
        {
            return null;
        }

        ticket.Mensajes = ticket.Mensajes
            .OrderBy(m => m.FechaCreacion)
            .ToList();

        ticket.Adjuntos = ticket.Adjuntos
            .OrderBy(a => a.FechaCreacion)
            .ToList();

        return _mapper.Map<TicketDto>(ticket);
    }

    public async Task<IReadOnlyCollection<TicketColaItemDto>> ObtenerColaAsync(TicketPrioridad prioridad, CancellationToken cancellationToken = default)
    {
        return await _contexto.Tickets
            .AsNoTracking()
            .Where(t => t.Prioridad == prioridad && t.EstadoAuditoria == 1)
            .OrderBy(t => t.FechaCreacion)
            .ProjectTo<TicketColaItemDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }

    public async Task<TicketDto?> ActualizarAuditoriaAsync(TicketActualizarAuditoriaDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.EstadoAuditoria is not (0 or 1))
        {
            throw new ArgumentOutOfRangeException(nameof(dto.EstadoAuditoria), "El estado de auditoría debe ser 0 o 1.");
        }

        var ticket = await _contexto.Tickets.FindAsync(new object[] { dto.TicketId }, cancellationToken);
        if (ticket is null)
        {
            return null;
        }

        ticket.EstadoAuditoria = dto.EstadoAuditoria;
        ticket.UltimaActividad = DateTime.UtcNow;

        await _contexto.SaveChangesAsync(cancellationToken);

        await NotificarAsignacionAsync(ticket, cancellationToken);

        return await ObtenerPorIdAsync(ticket.Id, cancellationToken);
    }

    public async Task<TicketDto?> ActualizarEstadoAtencionAsync(TicketActualizarEstadoAtencionDto dto, CancellationToken cancellationToken = default)
    {
        var ticket = await _contexto.Tickets.FindAsync(new object[] { dto.TicketId }, cancellationToken);
        if (ticket is null)
        {
            return null;
        }

        ticket.EstadoAtencion = dto.EstadoAtencion;
        ticket.ComentarioEstado = dto.ComentarioEstado;
        ticket.UltimaActividad = DateTime.UtcNow;

        await _contexto.SaveChangesAsync(cancellationToken);

        return await ObtenerPorIdAsync(ticket.Id, cancellationToken);
    }

    public async Task<TicketDto?> ActualizarAsignacionAsync(TicketActualizarAsignacionDto dto, CancellationToken cancellationToken = default)
    {
        var ticket = await _contexto.Tickets.FindAsync(new object[] { dto.TicketId }, cancellationToken);
        if (ticket is null)
        {
            return null;
        }

        await AsegurarSupervisorAsync(dto.SupervisorId, cancellationToken);
        ticket.SupervisorAsignadoId = dto.SupervisorId;
        ticket.UltimaActividad = DateTime.UtcNow;

        await _contexto.SaveChangesAsync(cancellationToken);

        return await ObtenerPorIdAsync(ticket.Id, cancellationToken);
    }

    public async Task<TicketDto?> TomarSiguienteAsync(TicketTomarSiguienteDto dto, CancellationToken cancellationToken = default)
    {
        await AsegurarSupervisorAsync(dto.SupervisorId, cancellationToken);

        await BloqueoAsignacion.WaitAsync(cancellationToken);
        try
        {
            var ticket = await _contexto.Tickets
                .Where(t => t.Prioridad == dto.Prioridad &&
                            t.EstadoAuditoria == 1 &&
                            t.SupervisorAsignadoId == null)
                .OrderBy(t => t.FechaCreacion)
                .FirstOrDefaultAsync(cancellationToken);

            if (ticket is null)
            {
                return null;
            }

            ticket.SupervisorAsignadoId = dto.SupervisorId;
            ticket.UltimaActividad = DateTime.UtcNow;

            await _contexto.SaveChangesAsync(cancellationToken);

            await NotificarAsignacionAsync(ticket, cancellationToken);

            return await ObtenerPorIdAsync(ticket.Id, cancellationToken);
        }
        finally
        {
            BloqueoAsignacion.Release();
        }
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        var ticket = await _contexto.Tickets.FindAsync(new object[] { id }, cancellationToken);
        if (ticket is null)
        {
            return false;
        }

        _contexto.Tickets.Remove(ticket);
        await _contexto.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<Persona> AsegurarPersonaExisteAsync(int personaId, CancellationToken cancellationToken)
    {
        var persona = await _contexto.Personas.FindAsync(new object[] { personaId }, cancellationToken);
        if (persona is null)
        {
            throw new KeyNotFoundException($"Persona {personaId} no existe.");
        }

        return persona;
    }

    private async Task<Persona> AsegurarSupervisorAsync(int supervisorId, CancellationToken cancellationToken)
    {
        var supervisor = await AsegurarPersonaExisteAsync(supervisorId, cancellationToken);
        if (supervisor.Rol != RolPersona.Supervisor && supervisor.Rol != RolPersona.Administrador)
        {
            throw new InvalidOperationException("Solo supervisores o administradores pueden tomar tickets.");
        }

        return supervisor;
    }

    private async Task NotificarTicketCreadoAsync(Ticket ticket, CancellationToken cancellationToken)
    {
        if (ticket.Solicitante is null)
        {
            await _contexto.Entry(ticket).Reference(t => t.Solicitante).LoadAsync(cancellationToken);
        }

        var destinatarios = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(ticket.Solicitante?.Correo))
        {
            destinatarios.Add(ticket.Solicitante.Correo);
        }

        var supervisores = await _contexto.Personas
            .Where(p => p.Rol == RolPersona.Supervisor || p.Rol == RolPersona.Administrador)
            .Select(p => p.Correo)
            .ToListAsync(cancellationToken);

        foreach (var correo in supervisores.Where(c => !string.IsNullOrWhiteSpace(c)))
        {
            destinatarios.Add(correo!);
        }

        if (!destinatarios.Any())
        {
            return;
        }

        var asunto = $"Ticket #{ticket.Id} creado - {ticket.Titulo}";
        var cuerpo = $"Se registró el ticket \"{ticket.Titulo}\" con prioridad {ticket.Prioridad}.";

        await _correoServicio.EnviarNotificacionTicketAsync(asunto, cuerpo, destinatarios, cancellationToken);
    }

    private async Task NotificarAsignacionAsync(Ticket ticket, CancellationToken cancellationToken)
    {
        await _contexto.Entry(ticket).Reference(t => t.Solicitante).LoadAsync(cancellationToken);
        await _contexto.Entry(ticket).Reference(t => t.SupervisorAsignado).LoadAsync(cancellationToken);

        var destinatarios = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(ticket.Solicitante?.Correo))
        {
            destinatarios.Add(ticket.Solicitante.Correo);
        }
        if (!string.IsNullOrWhiteSpace(ticket.SupervisorAsignado?.Correo))
        {
            destinatarios.Add(ticket.SupervisorAsignado.Correo);
        }

        if (!destinatarios.Any())
        {
            return;
        }

        var asunto = $"Ticket #{ticket.Id} asignado - {ticket.Titulo}";
        var cuerpo = $"El ticket \"{ticket.Titulo}\" fue asignado al supervisor {ticket.SupervisorAsignado?.NombreCompleto}.";

        await _correoServicio.EnviarNotificacionTicketAsync(asunto, cuerpo, destinatarios, cancellationToken);
    }
}
