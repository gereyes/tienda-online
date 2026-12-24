using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Business.Tiendas;
using TiendaOnline.Entities;

namespace TiendaOnline.Api.Controllers;

[ApiController]
[Route("api/tiendas")]
[Authorize(Roles = nameof(RolUsuario.Admin))]
public class TiendasController(ITiendaService service) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<TiendaResponse>>> Listar(CancellationToken cancellationToken)
    {
        var tiendas = await service.ListarAsync(cancellationToken);
        return Ok(tiendas);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<TiendaResponse>> Obtener(int id, CancellationToken cancellationToken)
    {
        var tienda = await service.ObtenerAsync(id, cancellationToken);
        if (tienda is null)
        {
            return NotFound();
        }

        return Ok(tienda);
    }

    [HttpPost]
    public async Task<ActionResult<TiendaResponse>> Crear(GuardarTiendaRequest request, CancellationToken cancellationToken)
    {
        var tienda = await service.CrearAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Obtener), new { id = tienda.Id }, tienda);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, GuardarTiendaRequest request, CancellationToken cancellationToken)
    {
        var actualizada = await service.ActualizarAsync(id, request, cancellationToken);
        if (!actualizada)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken cancellationToken)
    {
        var desactivada = await service.DesactivarAsync(id, cancellationToken);
        if (!desactivada)
        {
            return NotFound();
        }

        return NoContent();
    }
}
