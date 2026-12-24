using TiendaOnline.Entities;

namespace TiendaOnline.Business.Articulos;

public interface IArticuloRepository
{
    Task<IReadOnlyList<Articulo>> ListarActivosAsync(CancellationToken cancellationToken);

    Task<Articulo?> BuscarActivoAsync(int id, CancellationToken cancellationToken);

    void Agregar(Articulo articulo);

    Task<bool> GuardarCambiosAsync(CancellationToken cancellationToken);

    Task<bool> QuitarDeTiendaAsync(ArticuloTienda existencia, CancellationToken cancellationToken);
}
