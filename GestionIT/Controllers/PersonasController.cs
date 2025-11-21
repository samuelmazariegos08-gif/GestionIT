using GestionIT.Interfaces;
using GestionIT.Model;
using Microsoft.AspNetCore.Mvc;

namespace GestionIT.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonasController : ControllerBase
{
    private readonly IPersonaServicio _personaServicio;

    public PersonasController(IPersonaServicio personaServicio)
    {
        _personaServicio = personaServicio;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<PersonaDto>>> ObtenerTodos(CancellationToken cancellationToken)
    {
        var personas = await _personaServicio.ObtenerTodosAsync(cancellationToken);
        return Ok(personas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PersonaDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        var persona = await _personaServicio.ObtenerPorIdAsync(id, cancellationToken);
        if (persona is null)
        {
            return NotFound();
        }

        return Ok(persona);
    }
}
