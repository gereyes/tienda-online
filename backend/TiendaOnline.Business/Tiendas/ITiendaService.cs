namespace TiendaOnline.Business.Tiendas;

public interface ITiendaService
{
    Task<IReadOnlyList<TiendaResponse>> ListarAsync(CancellationToken cancellationToken);
    Task<TiendaResponse?> ObtenerAsync(int id, CancellationToken cancellationToken);
    Task<TiendaResponse> CrearAsync(GuardarTiendaRequest request, CancellationToken cancellationToken);

    Task<bool> ActualizarAsync(int id, GuardarTiendaRequest request, CancellationToken cancellationToken);

    Task<bool> DesactivarAsync(int id, CancellationToken cancellationToken);
}
