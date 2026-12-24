namespace TiendaOnline.Business.Compras;

public interface ICompraRepository
{
    Task<ResultadoCompra> ConfirmarAsync(int clienteId, IReadOnlyList<ArticuloCarrito> articulos, CancellationToken cancellationToken);
    Task<IReadOnlyList<FilaHistorial>> ObtenerHistorialAsync(int clienteId, CancellationToken cancellationToken);
}
