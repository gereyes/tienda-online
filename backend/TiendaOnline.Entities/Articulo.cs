namespace TiendaOnline.Entities;

public class Articulo
{
    public int Id { get; set; }
    public required string Codigo { get; set; }
    public required string Nombre { get; set; }
    public required string Descripcion { get; set; }
    public decimal Precio { get; set; }
    public string? ImagenUrl { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<ArticuloTienda> ArticulosTiendas { get; } = [];
}
