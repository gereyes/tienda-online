using TiendaOnline.Business.Articulos;
using TiendaOnline.Business.Clientes;

namespace TiendaOnline.Business.Compras;

public class CompraService(
    ICompraRepository repository,
    IClienteRepository clienteRepository,
    IArticuloRepository articuloRepository) : ICompraService
{
    public async Task<ConfirmacionCompra> ConfirmarAsync(int clienteId, ConfirmarCompraRequest request, CancellationToken cancellationToken)
    {
        var cliente = await clienteRepository.BuscarActivoAsync(clienteId, cancellationToken);
        if (cliente is null)
        {
            return new ConfirmacionCompra(null, "La cuenta del cliente no está activa.");
        }

        // Si el mismo artículo de la misma tienda viene repetido, se suman las cantidades.
        // Se ordenan para que dos compras al mismo tiempo no se bloqueen entre sí.
        var articulos = request.Articulos
            .GroupBy(a => new { a.ArticuloId, a.TiendaId })
            .Select(g => new ArticuloCarrito(g.Key.ArticuloId, g.Key.TiendaId, g.Sum(a => a.Cantidad)))
            .OrderBy(a => a.ArticuloId)
            .ThenBy(a => a.TiendaId)
            .ToList();

        var resultado = await repository.ConfirmarAsync(clienteId, articulos, cancellationToken);
        if (resultado.SinStock is not null)
        {
            var articulo = await articuloRepository.BuscarActivoAsync(resultado.SinStock.ArticuloId, cancellationToken);
            if (articulo is null)
            {
                return new ConfirmacionCompra(null, "Uno de los artículos ya no está disponible.");
            }

            return new ConfirmacionCompra(null, $"No hay stock suficiente de {articulo.Nombre}.");
        }

        return new ConfirmacionCompra(resultado.CompraId, null);
    }

    public async Task<IReadOnlyList<CompraResponse>> ListarPorClienteAsync(int clienteId, CancellationToken cancellationToken)
    {
        var filas = await repository.ObtenerHistorialAsync(clienteId, cancellationToken);

        // La vista trae una fila por artículo; aquí se juntan por compra.
        var compras = new List<CompraResponse>();
        foreach (var grupo in filas.GroupBy(f => f.CompraId))
        {
            var articulos = grupo
                .Select(f => new ArticuloComprado(f.ArticuloId, f.Articulo, f.Sucursal, f.Cantidad, f.PrecioUnitario))
                .ToList();

            var compra = grupo.First();
            compras.Add(new CompraResponse(compra.CompraId, compra.Fecha, compra.Total, articulos));
        }

        return compras;
    }
}
