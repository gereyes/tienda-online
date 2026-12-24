using Dapper;
using TiendaOnline.Business.Catalogo;

namespace TiendaOnline.Data.Repositories;

public class CatalogoRepository(ConexionSql conexionSql) : ICatalogoRepository
{
    public async Task<IReadOnlyList<ArticuloEnCatalogo>> BuscarAsync(int? tiendaId, string? texto, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT ArticuloId, Codigo, Nombre, Descripcion, Precio, ImagenUrl, TiendaId, Sucursal, Stock
            FROM CatalogoPorTienda
            WHERE (@tiendaId IS NULL OR TiendaId = @tiendaId)
              AND (@texto IS NULL OR CHARINDEX(@texto, Nombre) > 0 OR CHARINDEX(@texto, Descripcion) > 0)
            ORDER BY Nombre, Sucursal
            """;

        await using var conexion = conexionSql.Crear();
        var comando = new CommandDefinition(sql, new { tiendaId, texto }, cancellationToken: cancellationToken);
        var articulos = await conexion.QueryAsync<ArticuloEnCatalogo>(comando);

        return articulos.ToList();
    }
}
