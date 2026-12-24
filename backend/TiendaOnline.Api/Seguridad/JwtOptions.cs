using System.ComponentModel.DataAnnotations;

namespace TiendaOnline.Api.Seguridad;

public class JwtOptions
{
    public const string Seccion = "Jwt";

    /// <summary>Secreto con el que se firman los tokens. No va en appsettings.json.</summary>
    [Required, MinLength(32)]
    public string Clave { get; set; } = "";

    [Required]
    public string Emisor { get; set; } = "";

    [Required]
    public string Audiencia { get; set; } = "";

    [Range(1, 1440)]
    public int MinutosDeVigencia { get; set; }
}
