using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Business.Auth;
using TiendaOnline.Business.Clientes;
using TiendaOnline.Entities;

namespace TiendaOnline.Api.Controllers;

[ApiController]
[Route("api/clientes")]
[Authorize(Roles = nameof(RolUsuario.Admin))]
public class ClientesController(IClienteService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClienteResponse>>> Listar(CancellationToken cancellationToken)
    {
        var clientes = await service.ListarAsync(cancellationToken);
        return Ok(clientes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteResponse>> Obtener(int id, CancellationToken cancellationToken)
    {
        var cliente = await service.ObtenerAsync(id, cancellationToken);
        if (cliente is null)
        {
            return NotFound();
        }

        return Ok(cliente);
    }

    [HttpPost]
    public async Task<ActionResult<ClienteResponse>> Crear(RegistroRequest request, CancellationToken cancellationToken)
    {
        var cliente = await service.CrearAsync(request, cancellationToken);
        if (cliente is null)
        {
            return Problem(title: "El correo ya está registrado.", statusCode: StatusCodes.Status409Conflict);
        }

        return CreatedAtAction(nameof(Obtener), new { id = cliente.Id }, cliente);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarClienteRequest request, CancellationToken cancellationToken)
    {
        var actualizado = await service.ActualizarAsync(id, request, cancellationToken);
        if (!actualizado)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken cancellationToken)
    {
        var desactivado = await service.DesactivarAsync(id, cancellationToken);
        if (!desactivado)
        {
            return NotFound();
        }

        return NoContent();
    }
}
