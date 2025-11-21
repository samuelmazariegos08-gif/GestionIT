using GestionIT.Model;

namespace GestionIT.Interfaces;

public interface IPersonaServicio
{
    Task<PersonaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PersonaDto>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
}
