using GestionIT.Interfaces;
using GestionIT.Model;
using Microsoft.AspNetCore.Mvc;

namespace GestionIT.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:int}/mensajes")]
public class MensajesTicketController : ControllerBase
{
    private readonly IMensajeTicketServicio _mensajeServicio;

    public MensajesTicketController(IMensajeTicketServicio mensajeServicio)
    {
        _mensajeServicio = mensajeServicio;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<MensajeTicketDto>>> ObtenerMensajes(int ticketId, CancellationToken cancellationToken)
    {
        var mensajes = await _mensajeServicio.ObtenerMensajesAsync(ticketId, cancellationToken);
        return Ok(mensajes);
    }

    [HttpPost]
    public async Task<ActionResult<MensajeTicketDto>> AgregarMensaje(int ticketId, [FromBody] MensajeTicketCrearDto dto, CancellationToken cancellationToken)
    {
        if (dto.TicketId != ticketId)
        {
            return BadRequest("El identificador del ticket no coincide con el cuerpo de la solicitud.");
        }

        try
        {
            var mensaje = await _mensajeServicio.AgregarMensajeAsync(dto, cancellationToken);
            return Ok(mensaje);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
