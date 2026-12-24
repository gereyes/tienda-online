using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Business.Catalogo;

namespace TiendaOnline.Api.Controllers;

[ApiController]
[Route("api/catalogo")]
[AllowAnonymous]
public class CatalogoController(ICatalogoRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ArticuloEnCatalogo>>> Buscar(int? tiendaId, string? texto, CancellationToken cancellationToken)
    {
        var articulos = await repository.BuscarAsync(tiendaId, texto, cancellationToken);
        return Ok(articulos);
    }
}
