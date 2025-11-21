using AutoMapper;
using AutoMapper.QueryableExtensions;
using GestionIT.Data;
using GestionIT.Data.Entities;
using GestionIT.Interfaces;
using GestionIT.Model;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Service;

public class AdjuntoTicketServicio : IAdjuntoTicketServicio
{
    private readonly DGDbContext _contexto;
    private readonly IMapper _mapper;

    public AdjuntoTicketServicio(DGDbContext contexto, IMapper mapper)
    {
        _contexto = contexto;
        _mapper = mapper;
    }

    public async Task<AdjuntoTicketDto> AgregarAdjuntoAsync(int ticketId, AdjuntoTicketCrearDto dto, CancellationToken cancellationToken = default)
    {
        var ticket = await _contexto.Tickets.FindAsync(new object[] { ticketId }, cancellationToken);
        if (ticket is null)
        {
            throw new KeyNotFoundException($"Ticket {ticketId} no existe.");
        }

        Persona? subidoPor = null;
        if (dto.SubidoPorId.HasValue)
        {
            subidoPor = await _contexto.Personas.FindAsync(new object[] { dto.SubidoPorId.Value }, cancellationToken);
            if (subidoPor is null)
            {
                throw new KeyNotFoundException($"Persona {dto.SubidoPorId.Value} no existe.");
            }
        }

        var adjunto = new AdjuntoTicket
        {
            TicketId = ticketId,
            NombreArchivo = dto.NombreArchivo,
            UrlArchivo = dto.UrlArchivo,
            FechaCreacion = DateTime.UtcNow,
            SubidoPorId = dto.SubidoPorId
        };

        ticket.UltimaActividad = adjunto.FechaCreacion;

        _contexto.Add(adjunto);
        await _contexto.SaveChangesAsync(cancellationToken);

        await _contexto.Entry(adjunto).Reference(a => a.SubidoPor).LoadAsync(cancellationToken);

        return _mapper.Map<AdjuntoTicketDto>(adjunto);
    }

    public async Task<IReadOnlyCollection<AdjuntoTicketDto>> ObtenerAdjuntosAsync(int ticketId, CancellationToken cancellationToken = default)
    {
        return await _contexto.Set<AdjuntoTicket>()
            .AsNoTracking()
            .Where(a => a.TicketId == ticketId)
            .OrderBy(a => a.FechaCreacion)
            .ProjectTo<AdjuntoTicketDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
