namespace TiendaOnline.Entities;

/// <summary>Un artículo disponible en una tienda, con su existencia en esa sucursal.</summary>
public class ArticuloTienda
{
    public int ArticuloId { get; set; }
    public int TiendaId { get; set; }
    public DateTime Fecha { get; set; }
    public int Stock { get; set; }

    public Articulo Articulo { get; set; } = null!;
    public Tienda Tienda { get; set; } = null!;
}
