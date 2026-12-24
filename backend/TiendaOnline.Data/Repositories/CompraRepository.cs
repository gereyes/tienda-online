using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using TiendaOnline.Business.Compras;

namespace TiendaOnline.Data.Repositories;

public class CompraRepository(ConexionSql conexionSql) : ICompraRepository
{
    public async Task<ResultadoCompra> ConfirmarAsync(int clienteId, IReadOnlyList<ArticuloCarrito> articulos, CancellationToken cancellationToken)
    {
        await using var conexion = conexionSql.Crear();
        await conexion.OpenAsync(cancellationToken);

        // Si no se llega al Commit, la transacción se deshace y no se guarda nada.
        await using var transaccion = conexion.BeginTransaction();

        var compraId = await CrearCompraAsync(clienteId, transaccion, cancellationToken);

        foreach (var articulo in articulos)
        {
            var creado = await CrearDetalleAsync(compraId, articulo, transaccion, cancellationToken);
            if (!creado)
            {
                return new ResultadoCompra(null, articulo);
            }
        }

        await transaccion.CommitAsync(cancellationToken);
        return new ResultadoCompra(compraId, null);
    }

    public async Task<IReadOnlyList<FilaHistorial>> ObtenerHistorialAsync(int clienteId, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT CompraId, Fecha, Total, ArticuloId, Articulo, Sucursal, Cantidad, PrecioUnitario
            FROM HistorialCompras
            WHERE ClienteId = @clienteId
            ORDER BY Fecha DESC, CompraId DESC, Articulo
            """;

        await using var conexion = conexionSql.Crear();
        var comando = new CommandDefinition(sql, new { clienteId }, cancellationToken: cancellationToken);
        var filas = await conexion.QueryAsync<FilaHistorial>(comando);

        return filas
            .Select(f => f with { Fecha = DateTime.SpecifyKind(f.Fecha, DateTimeKind.Utc) })
            .ToList();
    }

    private static async Task<int> CrearCompraAsync(int clienteId, SqlTransaction transaccion, CancellationToken cancellationToken)
    {
        await using var comando = new SqlCommand("sp_createCompra", transaccion.Connection, transaccion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add(new SqlParameter("@cliente_id", clienteId));

        var id = await comando.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(id);
    }

    private static async Task<bool> CrearDetalleAsync(int compraId, ArticuloCarrito articulo, SqlTransaction transaccion, CancellationToken cancellationToken)
    {
        await using var comando = new SqlCommand("sp_createCompraDetalle", transaccion.Connection, transaccion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add(new SqlParameter("@compra_id", compraId));
        comando.Parameters.Add(new SqlParameter("@articulo_id", articulo.ArticuloId));
        comando.Parameters.Add(new SqlParameter("@tienda_id", articulo.TiendaId));
        comando.Parameters.Add(new SqlParameter("@cantidad", articulo.Cantidad));

        var creado = await comando.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(creado) == 1;
    }
}
