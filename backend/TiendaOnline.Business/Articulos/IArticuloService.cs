using TiendaOnline.Business.Comun;

namespace TiendaOnline.Business.Articulos;

public interface IArticuloService
{
    Task<IReadOnlyList<ArticuloResponse>> ListarAsync(CancellationToken cancellationToken);
    Task<ArticuloResponse?> ObtenerAsync(int id, CancellationToken cancellationToken);

    Task<ArticuloResponse?> CrearAsync(GuardarArticuloRequest request, CancellationToken cancellationToken);

    Task<ResultadoOperacion> ActualizarAsync(int id, GuardarArticuloRequest request, CancellationToken cancellationToken);
    Task<ResultadoOperacion> DesactivarAsync(int id, CancellationToken cancellationToken);
    Task<ResultadoOperacion> CambiarImagenAsync(int id, Stream contenido, CancellationToken cancellationToken);

    Task<ResultadoOperacion> GuardarExistenciaAsync(int id, int tiendaId, int stock, CancellationToken cancellationToken);

    Task<ResultadoOperacion> QuitarDeTiendaAsync(int id, int tiendaId, CancellationToken cancellationToken);
}
