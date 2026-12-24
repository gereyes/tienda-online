namespace TiendaOnline.Entities;

public class Tienda
{
    public int Id { get; set; }
    public required string Sucursal { get; set; }
    public required string Direccion { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<ArticuloTienda> ArticulosTiendas { get; } = [];
}
