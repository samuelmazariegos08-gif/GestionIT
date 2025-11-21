using GestionIT.Interfaces;
using GestionIT.Model;
using Microsoft.AspNetCore.Mvc;

namespace GestionIT.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:int}/adjuntos")]
public class AdjuntosTicketController : ControllerBase
{
    private readonly IAdjuntoTicketServicio _adjuntoServicio;

    public AdjuntosTicketController(IAdjuntoTicketServicio adjuntoServicio)
    {
        _adjuntoServicio = adjuntoServicio;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<AdjuntoTicketDto>>> ObtenerAdjuntos(int ticketId, CancellationToken cancellationToken)
    {
        var adjuntos = await _adjuntoServicio.ObtenerAdjuntosAsync(ticketId, cancellationToken);
        return Ok(adjuntos);
    }

    [HttpPost]
    public async Task<ActionResult<AdjuntoTicketDto>> AgregarAdjunto(int ticketId, [FromBody] AdjuntoTicketCrearDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var adjunto = await _adjuntoServicio.AgregarAdjuntoAsync(ticketId, dto, cancellationToken);
            return Ok(adjunto);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
