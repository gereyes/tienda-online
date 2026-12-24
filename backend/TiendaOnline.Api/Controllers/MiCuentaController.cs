using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Api.Seguridad;
using TiendaOnline.Business.Clientes;
using TiendaOnline.Entities;

namespace TiendaOnline.Api.Controllers;

[ApiController]
[Route("api/mi-cuenta")]
[Authorize(Roles = nameof(RolUsuario.Cliente))]
public class MiCuentaController(IClienteService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ClienteResponse>> Obtener(CancellationToken cancellationToken)
    {
        var cliente = await service.ObtenerAsync(User.ObtenerClienteId(), cancellationToken);
        if (cliente is null)
        {
            return NotFound();
        }

        return Ok(cliente);
    }

    [HttpPut]
    public async Task<IActionResult> Actualizar(ActualizarClienteRequest request, CancellationToken cancellationToken)
    {
        var actualizado = await service.ActualizarAsync(User.ObtenerClienteId(), request, cancellationToken);
        if (!actualizado)
        {
            return NotFound();
        }

        return NoContent();
    }
}
