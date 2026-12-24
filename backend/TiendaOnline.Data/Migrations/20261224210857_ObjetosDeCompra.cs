using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaOnline.Data.Migrations
{
    /// <inheritdoc />
    public partial class ObjetosDeCompra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(ScriptSql.Leer("fn_totalCompra.sql"));
            migrationBuilder.Sql(ScriptSql.Leer("CatalogoPorTienda.sql"));
            migrationBuilder.Sql(ScriptSql.Leer("HistorialCompras.sql"));
            migrationBuilder.Sql(ScriptSql.Leer("sp_createCompra.sql"));
            migrationBuilder.Sql(ScriptSql.Leer("sp_createCompraDetalle.sql"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE dbo.sp_createCompraDetalle;");
            migrationBuilder.Sql("DROP PROCEDURE dbo.sp_createCompra;");
            migrationBuilder.Sql("DROP VIEW dbo.HistorialCompras;");
            migrationBuilder.Sql("DROP VIEW dbo.CatalogoPorTienda;");
            migrationBuilder.Sql("DROP FUNCTION dbo.fn_totalCompra;");
        }
    }
}
