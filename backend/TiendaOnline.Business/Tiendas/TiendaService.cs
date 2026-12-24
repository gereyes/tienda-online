using TiendaOnline.Entities;

namespace TiendaOnline.Business.Tiendas;

public class TiendaService(ITiendaRepository repository) : ITiendaService
{
    public async Task<IReadOnlyList<TiendaResponse>> ListarAsync(CancellationToken cancellationToken)
    {
        var tiendas = await repository.ListarActivasAsync(cancellationToken);
        return tiendas.Select(ARespuesta).ToList();
    }

    public async Task<TiendaResponse?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        var tienda = await repository.BuscarActivaAsync(id, cancellationToken);
        if (tienda is null)
        {
            return null;
        }

        return ARespuesta(tienda);
    }

    public async Task<TiendaResponse> CrearAsync(GuardarTiendaRequest request, CancellationToken cancellationToken)
    {
        var tienda = new Tienda
        {
            Sucursal = request.Sucursal.Trim(),
            Direccion = request.Direccion.Trim()
        };

        repository.Agregar(tienda);
        await repository.GuardarCambiosAsync(cancellationToken);

        return ARespuesta(tienda);
    }

    public async Task<bool> ActualizarAsync(int id, GuardarTiendaRequest request, CancellationToken cancellationToken)
    {
        var tienda = await repository.BuscarActivaAsync(id, cancellationToken);
        if (tienda is null)
        {
            return false;
        }

        tienda.Sucursal = request.Sucursal.Trim();
        tienda.Direccion = request.Direccion.Trim();
        await repository.GuardarCambiosAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DesactivarAsync(int id, CancellationToken cancellationToken)
    {
        var tienda = await repository.BuscarActivaAsync(id, cancellationToken);
        if (tienda is null)
        {
            return false;
        }

        // No se borra: las compras anteriores todavía la necesitan.
        tienda.Activo = false;
        await repository.GuardarCambiosAsync(cancellationToken);

        return true;
    }

    private static TiendaResponse ARespuesta(Tienda tienda)
    {
        return new TiendaResponse(tienda.Id, tienda.Sucursal, tienda.Direccion);
    }
}
