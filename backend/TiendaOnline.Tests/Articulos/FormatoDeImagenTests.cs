using System.Text;
using TiendaOnline.Business.Articulos;

namespace TiendaOnline.Tests.Articulos;

public class FormatoDeImagenTests
{
    [Theory]
    [InlineData("FFD8FFE000104A4649460001", ".jpg")]
    [InlineData("89504E470D0A1A0A0000000D", ".png")]
    [InlineData("524946460000000057454250", ".webp")]
    [InlineData("4D5A90000300000004000000", null)]
    [InlineData("89504E47", null)]
    public async Task Detectar_UsaElContenidoDelArchivo(string bytes, string? esperado)
    {
        using var contenido = new MemoryStream(Convert.FromHexString(bytes));

        var extension = await FormatoDeImagen.DetectarExtensionAsync(contenido, CancellationToken.None);

        Assert.Equal(esperado, extension);
        Assert.Equal(0, contenido.Position);
    }

    [Fact]
    public async Task Detectar_RechazaUnaPaginaWeb()
    {
        using var contenido = new MemoryStream(Encoding.UTF8.GetBytes("<html><script>alert(1)</script></html>"));

        var extension = await FormatoDeImagen.DetectarExtensionAsync(contenido, CancellationToken.None);

        Assert.Null(extension);
    }
}
