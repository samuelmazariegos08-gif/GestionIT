using AutoMapper;
using AutoMapper.QueryableExtensions;
using GestionIT.Data;
using GestionIT.Data.Entities;
using GestionIT.Interfaces;
using GestionIT.Model;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Service;

public class MensajeTicketServicio : IMensajeTicketServicio
{
    private readonly DGDbContext _contexto;
    private readonly IMapper _mapper;

    public MensajeTicketServicio(DGDbContext contexto, IMapper mapper)
    {
        _contexto = contexto;
        _mapper = mapper;
    }

    public async Task<MensajeTicketDto> AgregarMensajeAsync(MensajeTicketCrearDto dto, CancellationToken cancellationToken = default)
    {
        var ticket = await _contexto.Tickets.FindAsync(new object[] { dto.TicketId }, cancellationToken);
        if (ticket is null)
        {
            throw new KeyNotFoundException($"Ticket {dto.TicketId} no existe.");
        }

        var autor = await _contexto.Personas.FindAsync(new object[] { dto.AutorId }, cancellationToken);
        if (autor is null)
        {
            throw new KeyNotFoundException($"Persona {dto.AutorId} no existe.");
        }

        var mensaje = new MensajeTicket
        {
            TicketId = dto.TicketId,
            AutorId = dto.AutorId,
            Contenido = dto.Contenido,
            FechaCreacion = DateTime.UtcNow
        };

        ticket.UltimaActividad = mensaje.FechaCreacion;

        _contexto.Mensajes.Add(mensaje);
        await _contexto.SaveChangesAsync(cancellationToken);

        await _contexto.Entry(mensaje).Reference(m => m.Autor).LoadAsync(cancellationToken);

        return _mapper.Map<MensajeTicketDto>(mensaje);
    }

    public async Task<IReadOnlyCollection<MensajeTicketDto>> ObtenerMensajesAsync(int ticketId, CancellationToken cancellationToken = default)
    {
        return await _contexto.Mensajes
            .AsNoTracking()
            .Where(m => m.TicketId == ticketId)
            .OrderBy(m => m.FechaCreacion)
            .ProjectTo<MensajeTicketDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
