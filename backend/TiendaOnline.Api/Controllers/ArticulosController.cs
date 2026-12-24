using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Business.Articulos;
using TiendaOnline.Business.Comun;
using TiendaOnline.Entities;

namespace TiendaOnline.Api.Controllers;

[ApiController]
[Route("api/articulos")]
[Authorize(Roles = nameof(RolUsuario.Admin))]
public class ArticulosController(IArticuloService service) : ControllerBase
{
    private const long TamanoMaximoDeImagen = 2 * 1024 * 1024;
    private const string CodigoRepetido = "Ya existe un artículo con ese código.";

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<ArticuloResponse>>> Listar(CancellationToken cancellationToken)
    {
        var articulos = await service.ListarAsync(cancellationToken);
        return Ok(articulos);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ArticuloResponse>> Obtener(int id, CancellationToken cancellationToken)
    {
        var articulo = await service.ObtenerAsync(id, cancellationToken);
        if (articulo is null)
        {
            return NotFound();
        }

        return Ok(articulo);
    }

    [HttpPost]
    public async Task<ActionResult<ArticuloResponse>> Crear(GuardarArticuloRequest request, CancellationToken cancellationToken)
    {
        var articulo = await service.CrearAsync(request, cancellationToken);
        if (articulo is null)
        {
            return Problem(title: CodigoRepetido, statusCode: StatusCodes.Status409Conflict);
        }

        return CreatedAtAction(nameof(Obtener), new { id = articulo.Id }, articulo);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, GuardarArticuloRequest request, CancellationToken cancellationToken)
    {
        var resultado = await service.ActualizarAsync(id, request, cancellationToken);
        return Responder(resultado, CodigoRepetido);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken cancellationToken)
    {
        var resultado = await service.DesactivarAsync(id, cancellationToken);
        return Responder(resultado);
    }

    [HttpPut("{id:int}/imagen")]
    [RequestSizeLimit(TamanoMaximoDeImagen + 64 * 1024)]
    public async Task<IActionResult> CambiarImagen(int id, IFormFile imagen, CancellationToken cancellationToken)
    {
        if (imagen.Length > TamanoMaximoDeImagen)
        {
            return Problem(title: "La imagen no debe pesar más de 2 MB.", statusCode: StatusCodes.Status400BadRequest);
        }

        await using var contenido = imagen.OpenReadStream();
        var resultado = await service.CambiarImagenAsync(id, contenido, cancellationToken);
        return Responder(resultado, "La imagen debe ser JPG, PNG o WebP.");
    }

    [HttpPut("{id:int}/tiendas/{tiendaId:int}")]
    public async Task<IActionResult> GuardarExistencia(int id, int tiendaId, GuardarExistenciaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await service.GuardarExistenciaAsync(id, tiendaId, request.Stock, cancellationToken);
        return Responder(resultado);
    }

    [HttpDelete("{id:int}/tiendas/{tiendaId:int}")]
    public async Task<IActionResult> QuitarDeTienda(int id, int tiendaId, CancellationToken cancellationToken)
    {
        var resultado = await service.QuitarDeTiendaAsync(id, tiendaId, cancellationToken);
        return Responder(resultado, "El artículo ya se vendió en esa tienda. Puedes dejar su stock en 0.");
    }

    private IActionResult Responder(ResultadoOperacion resultado, string? mensajeDeError = null)
    {
        switch (resultado)
        {
            case ResultadoOperacion.Ok:
                return NoContent();
            case ResultadoOperacion.NoEncontrado:
                return NotFound();
            case ResultadoOperacion.Conflicto:
                return Problem(title: mensajeDeError, statusCode: StatusCodes.Status409Conflict);
            default:
                return Problem(title: mensajeDeError, statusCode: StatusCodes.Status400BadRequest);
        }
    }
}
