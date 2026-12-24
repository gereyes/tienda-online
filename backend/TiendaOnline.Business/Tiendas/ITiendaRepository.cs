using TiendaOnline.Entities;

namespace TiendaOnline.Business.Tiendas;

public interface ITiendaRepository
{
    Task<IReadOnlyList<Tienda>> ListarActivasAsync(CancellationToken cancellationToken);
    Task<Tienda?> BuscarActivaAsync(int id, CancellationToken cancellationToken);
    void Agregar(Tienda tienda);
    Task GuardarCambiosAsync(CancellationToken cancellationToken);
}
