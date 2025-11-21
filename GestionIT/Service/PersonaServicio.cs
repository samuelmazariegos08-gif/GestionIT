using AutoMapper;
using AutoMapper.QueryableExtensions;
using GestionIT.Data;
using GestionIT.Interfaces;
using GestionIT.Model;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Service;

public class PersonaServicio : IPersonaServicio
{
    private readonly DGDbContext _contexto;
    private readonly IMapper _mapper;

    public PersonaServicio(DGDbContext contexto, IMapper mapper)
    {
        _contexto = contexto;
        _mapper = mapper;
    }

    public async Task<PersonaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _contexto.Personas
            .AsNoTracking()
            .Where(p => p.Id == id)
            .ProjectTo<PersonaDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<PersonaDto>> ObtenerTodosAsync(CancellationToken cancellationToken = default)
    {
        return await _contexto.Personas
            .AsNoTracking()
            .ProjectTo<PersonaDto>(_mapper.ConfigurationProvider)
            .OrderBy(p => p.NombreCompleto)
            .ToListAsync(cancellationToken);
    }
}
