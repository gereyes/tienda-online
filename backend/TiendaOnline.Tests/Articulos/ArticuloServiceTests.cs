using Moq;
using TiendaOnline.Business.Articulos;
using TiendaOnline.Business.Comun;
using TiendaOnline.Business.Tiendas;
using TiendaOnline.Entities;

namespace TiendaOnline.Tests.Articulos;

public class ArticuloServiceTests
{
    private static readonly byte[] Png = Convert.FromHexString("89504E470D0A1A0A0000000D");

    private readonly Mock<IArticuloRepository> _repository = new();
    private readonly Mock<ITiendaRepository> _tiendas = new();
    private readonly Mock<IAlmacenDeImagenes> _almacen = new();
    private readonly ArticuloService _service;

    public ArticuloServiceTests()
    {
        _service = new ArticuloService(_repository.Object, _tiendas.Object, _almacen.Object);
        AlGuardarResponder(true);
    }

    [Fact]
    public async Task Crear_NormalizaElCodigo()
    {
        Articulo? agregado = null;
        _repository.Setup(r => r.Agregar(It.IsAny<Articulo>())).Callback<Articulo>(a => agregado = a);

        await _service.CrearAsync(Request(codigo: " m-01 "), CancellationToken.None);

        Assert.Equal("M-01", agregado?.Codigo);
    }

    [Fact]
    public async Task Crear_ConCodigoRepetido_DevuelveNull()
    {
        AlGuardarResponder(false);

        var articulo = await _service.CrearAsync(Request(), CancellationToken.None);

        Assert.Null(articulo);
    }

    [Fact]
    public async Task Actualizar_ConCodigoRepetido_DevuelveConflicto()
    {
        ExisteArticulo();
        AlGuardarResponder(false);

        var resultado = await _service.ActualizarAsync(10, Request(), CancellationToken.None);

        Assert.Equal(ResultadoOperacion.Conflicto, resultado);
    }

    [Fact]
    public async Task Desactivar_MarcaElArticuloComoInactivo()
    {
        var articulo = ExisteArticulo();

        var resultado = await _service.DesactivarAsync(10, CancellationToken.None);

        Assert.Equal(ResultadoOperacion.Ok, resultado);
        Assert.False(articulo.Activo);
    }

    [Fact]
    public async Task GuardarExistencia_SiNoEstabaEnLaTienda_LoAgrega()
    {
        var articulo = ExisteArticulo();
        ExisteTienda();

        await _service.GuardarExistenciaAsync(10, 1, 50, CancellationToken.None);

        var existencia = Assert.Single(articulo.ArticulosTiendas);
        Assert.Equal(1, existencia.TiendaId);
        Assert.Equal(50, existencia.Stock);
    }

    [Fact]
    public async Task GuardarExistencia_SiYaEstabaEnLaTienda_SoloCambiaElStock()
    {
        var articulo = ExisteArticulo();
        articulo.ArticulosTiendas.Add(new ArticuloTienda { ArticuloId = 10, TiendaId = 1, Stock = 5 });
        ExisteTienda();

        await _service.GuardarExistenciaAsync(10, 1, 50, CancellationToken.None);

        Assert.Equal(50, Assert.Single(articulo.ArticulosTiendas).Stock);
    }

    [Fact]
    public async Task GuardarExistencia_SiLaTiendaNoExiste_NoGuardaNada()
    {
        ExisteArticulo();

        var resultado = await _service.GuardarExistenciaAsync(10, 99, 50, CancellationToken.None);

        Assert.Equal(ResultadoOperacion.NoEncontrado, resultado);
        _repository.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task QuitarDeTienda_SiYaSeVendio_DevuelveConflicto()
    {
        var articulo = ExisteArticulo();
        articulo.ArticulosTiendas.Add(new ArticuloTienda { ArticuloId = 10, TiendaId = 1 });
        _repository.Setup(r => r.QuitarDeTiendaAsync(It.IsAny<ArticuloTienda>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var resultado = await _service.QuitarDeTiendaAsync(10, 1, CancellationToken.None);

        Assert.Equal(ResultadoOperacion.Conflicto, resultado);
    }

    [Fact]
    public async Task CambiarImagen_GuardaLaNuevaYEliminaLaAnterior()
    {
        var articulo = ExisteArticulo();
        articulo.ImagenUrl = "/imagenes/anterior.png";
        _almacen.Setup(a => a.GuardarAsync(It.IsAny<Stream>(), ".png", It.IsAny<CancellationToken>())).ReturnsAsync("/imagenes/nueva.png");

        var resultado = await _service.CambiarImagenAsync(10, new MemoryStream(Png), CancellationToken.None);

        Assert.Equal(ResultadoOperacion.Ok, resultado);
        Assert.Equal("/imagenes/nueva.png", articulo.ImagenUrl);
        _almacen.Verify(a => a.Eliminar("/imagenes/anterior.png"), Times.Once());
    }

    [Fact]
    public async Task CambiarImagen_SiNoEsUnaImagen_NoGuardaElArchivo()
    {
        ExisteArticulo();

        var resultado = await _service.CambiarImagenAsync(10, new MemoryStream(new byte[100]), CancellationToken.None);

        Assert.Equal(ResultadoOperacion.DatosInvalidos, resultado);
        _almacen.Verify(a => a.GuardarAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    private static GuardarArticuloRequest Request(string codigo = "M-01")
    {
        return new GuardarArticuloRequest(codigo, "Mouse", "Mouse inalámbrico", 100m);
    }

    private Articulo ExisteArticulo()
    {
        var articulo = new Articulo { Id = 10, Codigo = "M-01", Nombre = "Mouse", Descripcion = "Mouse inalámbrico", Precio = 100m };
        _repository.Setup(r => r.BuscarActivoAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(articulo);
        return articulo;
    }

    private void ExisteTienda()
    {
        _tiendas.Setup(r => r.BuscarActivaAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Tienda { Id = 1, Sucursal = "Centro", Direccion = "Juárez 1" });
    }

    private void AlGuardarResponder(bool guardado)
    {
        _repository.Setup(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>())).ReturnsAsync(guardado);
    }
}
