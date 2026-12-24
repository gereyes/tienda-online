using TiendaOnline.Entities;

namespace TiendaOnline.Business.Clientes;

public interface IClienteRepository
{
    Task<IReadOnlyList<Cliente>> ListarActivosAsync(CancellationToken cancellationToken);

    Task<Cliente?> BuscarActivoAsync(int id, CancellationToken cancellationToken);

    Task GuardarCambiosAsync(CancellationToken cancellationToken);
}
