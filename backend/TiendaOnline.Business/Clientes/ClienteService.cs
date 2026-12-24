using TiendaOnline.Business.Auth;
using TiendaOnline.Entities;

namespace TiendaOnline.Business.Clientes;

public class ClienteService(
    IClienteRepository repository,
    IUsuarioRepository usuarioRepository,
    IPasswordHasher passwordHasher) : IClienteService
{
    public async Task<IReadOnlyList<ClienteResponse>> ListarAsync(CancellationToken cancellationToken)
    {
        var clientes = await repository.ListarActivosAsync(cancellationToken);
        return clientes.Select(c => ARespuesta(c, c.Usuario)).ToList();
    }

    public async Task<ClienteResponse?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        var cliente = await repository.BuscarActivoAsync(id, cancellationToken);
        if (cliente is null)
        {
            return null;
        }

        return ARespuesta(cliente, cliente.Usuario);
    }

    public async Task<ClienteResponse?> CrearAsync(RegistroRequest request, CancellationToken cancellationToken)
    {
        var usuario = CuentaDeCliente.Crear(request, passwordHasher);

        var agregado = await usuarioRepository.AgregarAsync(usuario, cancellationToken);
        if (!agregado)
        {
            return null;
        }

        return ARespuesta(usuario.Cliente!, usuario);
    }

    public async Task<bool> ActualizarAsync(int id, ActualizarClienteRequest request, CancellationToken cancellationToken)
    {
        var cliente = await repository.BuscarActivoAsync(id, cancellationToken);
        if (cliente is null)
        {
            return false;
        }

        cliente.Nombre = request.Nombre.Trim();
        cliente.Apellidos = request.Apellidos.Trim();
        cliente.Direccion = request.Direccion.Trim();
        await repository.GuardarCambiosAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DesactivarAsync(int id, CancellationToken cancellationToken)
    {
        var cliente = await repository.BuscarActivoAsync(id, cancellationToken);
        if (cliente is null)
        {
            return false;
        }

        // Se desactiva la cuenta: ya no podrá iniciar sesión, pero su historial se conserva.
        cliente.Usuario.Activo = false;
        await repository.GuardarCambiosAsync(cancellationToken);

        return true;
    }

    private static ClienteResponse ARespuesta(Cliente cliente, Usuario usuario)
    {
        return new ClienteResponse(cliente.Id, usuario.Email, cliente.Nombre, cliente.Apellidos, cliente.Direccion);
    }
}
