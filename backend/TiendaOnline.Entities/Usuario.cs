namespace TiendaOnline.Entities;

/// <summary>Cuenta con la que una persona inicia sesión.</summary>
public class Usuario
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public RolUsuario Rol { get; set; }
    public bool Activo { get; set; } = true;

    /// <summary>Es null cuando el usuario es administrador.</summary>
    public Cliente? Cliente { get; set; }
}
