namespace TiendaOnline.Business.Catalogo;

public interface ICatalogoRepository
{
    Task<IReadOnlyList<ArticuloEnCatalogo>> BuscarAsync(int? tiendaId, string? texto, CancellationToken cancellationToken);
}
