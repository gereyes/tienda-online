namespace TiendaOnline.Business.Articulos;

public static class FormatoDeImagen
{
    private const int BytesNecesarios = 12;

    /// <returns>La extensión, o null si no es JPG, PNG o WebP.</returns>
    public static async Task<string?> DetectarExtensionAsync(Stream contenido, CancellationToken cancellationToken)
    {
        var inicio = new byte[BytesNecesarios];
        var leidos = await contenido.ReadAtLeastAsync(inicio, BytesNecesarios, throwOnEndOfStream: false, cancellationToken);
        contenido.Position = 0;

        if (leidos < BytesNecesarios)
        {
            return null;
        }

        if (inicio.AsSpan().StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
        {
            return ".jpg";
        }

        if (inicio.AsSpan().StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
        {
            return ".png";
        }

        if (inicio.AsSpan(0, 4).SequenceEqual("RIFF"u8) && inicio.AsSpan(8, 4).SequenceEqual("WEBP"u8))
        {
            return ".webp";
        }

        return null;
    }
}
