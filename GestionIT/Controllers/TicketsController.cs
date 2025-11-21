using GestionIT.Data.Entities;
using GestionIT.Interfaces;
using GestionIT.Model;
using Microsoft.AspNetCore.Mvc;

namespace GestionIT.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketServicio _ticketServicio;

    public TicketsController(ITicketServicio ticketServicio)
    {
        _ticketServicio = ticketServicio;
    }

    [HttpPost]
    public async Task<ActionResult<TicketDto>> CrearTicket([FromBody] TicketCrearDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var ticket = await _ticketServicio.CrearAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = ticket.Id }, ticket);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        var ticket = await _ticketServicio.ObtenerPorIdAsync(id, cancellationToken);
        if (ticket is null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    [HttpGet("cola/{prioridad}")]
    public async Task<ActionResult<IReadOnlyCollection<TicketColaItemDto>>> ObtenerCola(TicketPrioridad prioridad, CancellationToken cancellationToken)
    {
        var cola = await _ticketServicio.ObtenerColaAsync(prioridad, cancellationToken);
        return Ok(cola);
    }

    [HttpPut("auditoria")]
    public async Task<ActionResult<TicketDto>> ActualizarAuditoria([FromBody] TicketActualizarAuditoriaDto dto, CancellationToken cancellationToken)
    {
        TicketDto? ticket;
        try
        {
            ticket = await _ticketServicio.ActualizarAuditoriaAsync(dto, cancellationToken);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(ex.Message);
        }

        if (ticket is null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    [HttpPut("estado-atencion")]
    public async Task<ActionResult<TicketDto>> ActualizarEstadoAtencion([FromBody] TicketActualizarEstadoAtencionDto dto, CancellationToken cancellationToken)
    {
        var ticket = await _ticketServicio.ActualizarEstadoAtencionAsync(dto, cancellationToken);
        if (ticket is null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    [HttpPut("asignacion")]
    public async Task<ActionResult<TicketDto>> ActualizarAsignacion([FromBody] TicketActualizarAsignacionDto dto, CancellationToken cancellationToken)
    {
        TicketDto? ticket;
        try
        {
            ticket = await _ticketServicio.ActualizarAsignacionAsync(dto, cancellationToken);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }

        if (ticket is null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    [HttpPost("tomar-siguiente")]
    public async Task<ActionResult<TicketDto>> TomarSiguiente([FromBody] TicketTomarSiguienteDto dto, CancellationToken cancellationToken)
    {
        TicketDto? ticket;
        try
        {
            ticket = await _ticketServicio.TomarSiguienteAsync(dto, cancellationToken);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }

        if (ticket is null)
        {
            return NoContent();
        }

        return Ok(ticket);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        var eliminado = await _ticketServicio.EliminarAsync(id, cancellationToken);
        if (!eliminado)
        {
            return NotFound();
        }

        return NoContent();
    }
}
