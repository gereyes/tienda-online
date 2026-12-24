namespace TiendaOnline.Entities;

public class CompraDetalle
{
    public int Id { get; set; }
    public int CompraId { get; set; }
    public int ArticuloId { get; set; }
    public int TiendaId { get; set; }
    public int Cantidad { get; set; }

    /// <summary>Precio cobrado al momento de la compra. No cambia si el artículo sube de precio.</summary>
    public decimal PrecioUnitario { get; set; }

    public Compra Compra { get; set; } = null!;
    public ArticuloTienda ArticuloTienda { get; set; } = null!;
}
