namespace TiendaOnline.Business.Compras;

public interface ICompraService
{
    Task<ConfirmacionCompra> ConfirmarAsync(int clienteId, ConfirmarCompraRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<CompraResponse>> ListarPorClienteAsync(int clienteId, CancellationToken cancellationToken);
}
