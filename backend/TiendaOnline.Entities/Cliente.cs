namespace TiendaOnline.Entities;

public class Cliente
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public required string Nombre { get; set; }
    public required string Apellidos { get; set; }
    public required string Direccion { get; set; }

    public Usuario Usuario { get; set; } = null!;
    public ICollection<Compra> Compras { get; } = [];
}
