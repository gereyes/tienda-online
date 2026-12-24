using Moq;
using TiendaOnline.Business.Articulos;
using TiendaOnline.Business.Clientes;
using TiendaOnline.Business.Compras;
using TiendaOnline.Entities;

namespace TiendaOnline.Tests.Compras;

public class CompraServiceTests
{
    private readonly Mock<ICompraRepository> _repository = new();
    private readonly Mock<IClienteRepository> _clientes = new();
    private readonly Mock<IArticuloRepository> _articulos = new();
    private readonly CompraService _service;

    public CompraServiceTests()
    {
        _service = new CompraService(_repository.Object, _clientes.Object, _articulos.Object);
    }

    [Fact]
    public async Task Confirmar_SumaLosArticulosRepetidosDeLaMismaTienda()
    {
        ExisteCliente();
        IReadOnlyList<ArticuloCarrito> enviados = [];
        _repository.Setup(r => r.ConfirmarAsync(7, It.IsAny<IReadOnlyList<ArticuloCarrito>>(), It.IsAny<CancellationToken>()))
            .Callback<int, IReadOnlyList<ArticuloCarrito>, CancellationToken>((_, articulos, _) => enviados = articulos)
            .ReturnsAsync(new ResultadoCompra(1, null));

        var request = new ConfirmarCompraRequest([
            new ArticuloCarrito(10, 1, 2),
            new ArticuloCarrito(10, 1, 3),
            new ArticuloCarrito(10, 2, 1)
        ]);
        var resultado = await _service.ConfirmarAsync(7, request, CancellationToken.None);

        Assert.Equal(1, resultado.CompraId);
        Assert.Equal([new ArticuloCarrito(10, 1, 5), new ArticuloCarrito(10, 2, 1)], enviados);
    }

    [Fact]
    public async Task Confirmar_SinStock_DiceQueArticuloFalta()
    {
        ExisteCliente();
        var sinStock = new ArticuloCarrito(10, 1, 2);
        _repository.Setup(r => r.ConfirmarAsync(7, It.IsAny<IReadOnlyList<ArticuloCarrito>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ResultadoCompra(null, sinStock));
        _articulos.Setup(r => r.BuscarActivoAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Articulo { Id = 10, Codigo = "M-01", Nombre = "Mouse", Descripcion = "Mouse", Precio = 100m });

        var resultado = await _service.ConfirmarAsync(7, new ConfirmarCompraRequest([sinStock]), CancellationToken.None);

        Assert.Null(resultado.CompraId);
        Assert.Equal("No hay stock suficiente de Mouse.", resultado.Error);
    }

    [Fact]
    public async Task Confirmar_ConCuentaDesactivada_NoCompra()
    {
        var request = new ConfirmarCompraRequest([new ArticuloCarrito(10, 1, 2)]);

        var resultado = await _service.ConfirmarAsync(7, request, CancellationToken.None);

        Assert.NotNull(resultado.Error);
        _repository.Verify(r => r.ConfirmarAsync(It.IsAny<int>(), It.IsAny<IReadOnlyList<ArticuloCarrito>>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task ListarPorCliente_JuntaLosArticulosDeCadaCompra()
    {
        var fecha = new DateTime(2026, 12, 24, 0, 0, 0, DateTimeKind.Utc);
        _repository.Setup(r => r.ObtenerHistorialAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync([
            new FilaHistorial(2, fecha, 100m, 10, "Mouse", "Norte", 1, 100m),
            new FilaHistorial(1, fecha, 500m, 10, "Mouse", "Centro", 2, 100m),
            new FilaHistorial(1, fecha, 500m, 11, "Teclado", "Centro", 1, 300m)
        ]);

        var compras = await _service.ListarPorClienteAsync(7, CancellationToken.None);

        Assert.Equal(2, compras.Count);
        Assert.Equal(2, compras[0].Id);
        Assert.Equal(500m, compras[1].Total);
        Assert.Equal(2, compras[1].Articulos.Count);
    }

    [Fact]
    public async Task ListarPorCliente_SinCompras_DevuelveListaVacia()
    {
        _repository.Setup(r => r.ObtenerHistorialAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var compras = await _service.ListarPorClienteAsync(7, CancellationToken.None);

        Assert.Empty(compras);
    }

    private void ExisteCliente()
    {
        _clientes.Setup(r => r.BuscarActivoAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Cliente { Id = 7, Nombre = "Ana", Apellidos = "López", Direccion = "Calle 5" });
    }
}
