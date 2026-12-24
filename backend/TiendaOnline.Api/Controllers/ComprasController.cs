using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Api.Seguridad;
using TiendaOnline.Business.Compras;
using TiendaOnline.Entities;

namespace TiendaOnline.Api.Controllers;

[ApiController]
[Route("api")]
public class ComprasController(ICompraService service) : ControllerBase
{
    [HttpPost("compras")]
    [Authorize(Roles = nameof(RolUsuario.Cliente))]
    [ProducesResponseType<CompraConfirmadaResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<CompraConfirmadaResponse>> Confirmar(ConfirmarCompraRequest request, CancellationToken cancellationToken)
    {
        var resultado = await service.ConfirmarAsync(User.ObtenerClienteId(), request, cancellationToken);
        if (resultado.CompraId is null)
        {
            return Problem(title: resultado.Error, statusCode: StatusCodes.Status409Conflict);
        }

        return StatusCode(StatusCodes.Status201Created, new CompraConfirmadaResponse(resultado.CompraId.Value));
    }

    [HttpGet("mi-cuenta/compras")]
    [Authorize(Roles = nameof(RolUsuario.Cliente))]
    public async Task<ActionResult<IReadOnlyList<CompraResponse>>> MisCompras(CancellationToken cancellationToken)
    {
        var compras = await service.ListarPorClienteAsync(User.ObtenerClienteId(), cancellationToken);
        return Ok(compras);
    }

    [HttpGet("clientes/{clienteId:int}/compras")]
    [Authorize(Roles = nameof(RolUsuario.Admin))]
    public async Task<ActionResult<IReadOnlyList<CompraResponse>>> ComprasDeCliente(int clienteId, CancellationToken cancellationToken)
    {
        var compras = await service.ListarPorClienteAsync(clienteId, cancellationToken);
        return Ok(compras);
    }
}
