using TiendaOnline.Business.Auth;

namespace TiendaOnline.Business.Clientes;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteResponse>> ListarAsync(CancellationToken cancellationToken);
    Task<ClienteResponse?> ObtenerAsync(int id, CancellationToken cancellationToken);

    Task<ClienteResponse?> CrearAsync(RegistroRequest request, CancellationToken cancellationToken);

    Task<bool> ActualizarAsync(int id, ActualizarClienteRequest request, CancellationToken cancellationToken);

    Task<bool> DesactivarAsync(int id, CancellationToken cancellationToken);
}
