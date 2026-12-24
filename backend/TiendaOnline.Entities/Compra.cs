namespace TiendaOnline.Entities;

public class Compra
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public DateTime Fecha { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public ICollection<CompraDetalle> Detalles { get; } = [];
}
