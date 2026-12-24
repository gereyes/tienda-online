using Microsoft.Extensions.FileProviders;

namespace TiendaOnline.Api.Imagenes;

public static class ImagenesExtensions
{
    public static void UseImagenes(this WebApplication app)
    {
        var carpeta = AlmacenDeImagenesEnDisco.ObtenerCarpeta(app.Environment);
        Directory.CreateDirectory(carpeta);

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(carpeta),
            RequestPath = AlmacenDeImagenesEnDisco.RutaPublica,
            OnPrepareResponse = context => context.Context.Response.Headers.XContentTypeOptions = "nosniff"
        });
    }
}
