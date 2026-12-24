using TiendaOnline.Business.Articulos;

namespace TiendaOnline.Api.Imagenes;

public class AlmacenDeImagenesEnDisco(IWebHostEnvironment environment) : IAlmacenDeImagenes
{
    public const string RutaPublica = "/imagenes";

    private readonly string _carpeta = ObtenerCarpeta(environment);

    public static string ObtenerCarpeta(IWebHostEnvironment environment)
    {
        return Path.Combine(environment.ContentRootPath, "almacen", "imagenes");
    }

    public async Task<string> GuardarAsync(Stream contenido, string extension, CancellationToken cancellationToken)
    {
        // El nombre lo genera el servidor; el que envía el usuario nunca se usa.
        var nombre = $"{Guid.NewGuid():N}{extension}";

        await using var archivo = File.Create(Path.Combine(_carpeta, nombre));
        await contenido.CopyToAsync(archivo, cancellationToken);

        return $"{RutaPublica}/{nombre}";
    }

    public void Eliminar(string imagenUrl)
    {
        File.Delete(Path.Combine(_carpeta, Path.GetFileName(imagenUrl)));
    }
}
