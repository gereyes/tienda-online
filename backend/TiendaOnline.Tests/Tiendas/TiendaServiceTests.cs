using Moq;
using TiendaOnline.Business.Tiendas;
using TiendaOnline.Entities;

namespace TiendaOnline.Tests.Tiendas;

public class TiendaServiceTests
{
    private readonly Mock<ITiendaRepository> _repository = new();
    private readonly TiendaService _service;

    public TiendaServiceTests()
    {
        _service = new TiendaService(_repository.Object);
    }

    [Fact]
    public async Task Crear_GuardaLaTiendaActivaYSinEspaciosSobrantes()
    {
        Tienda? guardada = null;
        _repository.Setup(r => r.Agregar(It.IsAny<Tienda>())).Callback<Tienda>(t => guardada = t);

        await _service.CrearAsync(new GuardarTiendaRequest("  Centro ", " Juárez 1 "), CancellationToken.None);

        Assert.NotNull(guardada);
        Assert.Equal("Centro", guardada.Sucursal);
        Assert.Equal("Juárez 1", guardada.Direccion);
        Assert.True(guardada.Activo);
        VerificarQueSeGuardo(Times.Once());
    }

    [Fact]
    public async Task Obtener_SiNoExiste_DevuelveNull()
    {
        var resultado = await _service.ObtenerAsync(99, CancellationToken.None);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task Actualizar_CambiaLosDatos()
    {
        var tienda = ExisteTienda(1);

        var actualizada = await _service.ActualizarAsync(1, new GuardarTiendaRequest("Norte", "Hidalgo 9"), CancellationToken.None);

        Assert.True(actualizada);
        Assert.Equal("Norte", tienda.Sucursal);
        Assert.Equal("Hidalgo 9", tienda.Direccion);
        VerificarQueSeGuardo(Times.Once());
    }

    [Fact]
    public async Task Actualizar_SiNoExiste_NoGuardaNada()
    {
        var actualizada = await _service.ActualizarAsync(99, new GuardarTiendaRequest("Norte", "Hidalgo 9"), CancellationToken.None);

        Assert.False(actualizada);
        VerificarQueSeGuardo(Times.Never());
    }

    [Fact]
    public async Task Desactivar_MarcaLaTiendaComoInactiva()
    {
        var tienda = ExisteTienda(1);

        var desactivada = await _service.DesactivarAsync(1, CancellationToken.None);

        Assert.True(desactivada);
        Assert.False(tienda.Activo);
        VerificarQueSeGuardo(Times.Once());
    }

    [Fact]
    public async Task Desactivar_SiNoExiste_NoGuardaNada()
    {
        var desactivada = await _service.DesactivarAsync(99, CancellationToken.None);

        Assert.False(desactivada);
        VerificarQueSeGuardo(Times.Never());
    }

    private Tienda ExisteTienda(int id)
    {
        var tienda = new Tienda { Id = id, Sucursal = "Centro", Direccion = "Juárez 1" };
        _repository.Setup(r => r.BuscarActivaAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(tienda);
        return tienda;
    }

    private void VerificarQueSeGuardo(Times veces)
    {
        _repository.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), veces);
    }
}
