using Moq;
using TiendaOnline.Business.Auth;
using TiendaOnline.Business.Clientes;
using TiendaOnline.Entities;

namespace TiendaOnline.Tests.Clientes;

public class ClienteServiceTests
{
    private readonly Mock<IClienteRepository> _repository = new();
    private readonly Mock<IUsuarioRepository> _usuarios = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly ClienteService _service;

    public ClienteServiceTests()
    {
        _hasher.Setup(h => h.Hashear(It.IsAny<string>())).Returns("hash");
        _service = new ClienteService(_repository.Object, _usuarios.Object, _hasher.Object);
    }

    [Fact]
    public async Task Crear_GuardaLaCuentaConRolCliente()
    {
        Usuario? agregado = null;
        _usuarios.Setup(r => r.AgregarAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()))
            .Callback<Usuario, CancellationToken>((usuario, _) => agregado = usuario)
            .ReturnsAsync(true);

        var cliente = await _service.CrearAsync(Registro(), CancellationToken.None);

        Assert.Equal("ana@correo.com", cliente?.Email);
        Assert.Equal(RolUsuario.Cliente, agregado?.Rol);
        Assert.Equal("hash", agregado?.PasswordHash);
    }

    [Fact]
    public async Task Crear_ConCorreoRepetido_DevuelveNull()
    {
        _usuarios.Setup(r => r.AgregarAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var cliente = await _service.CrearAsync(Registro(), CancellationToken.None);

        Assert.Null(cliente);
    }

    [Fact]
    public async Task Actualizar_CambiaLosDatos()
    {
        var cliente = ExisteCliente();

        var actualizado = await _service.ActualizarAsync(7, new ActualizarClienteRequest("Ana María", "Pérez", " Calle 9 "), CancellationToken.None);

        Assert.True(actualizado);
        Assert.Equal("Ana María", cliente.Nombre);
        Assert.Equal("Calle 9", cliente.Direccion);
    }

    [Fact]
    public async Task Desactivar_DesactivaLaCuentaDelCliente()
    {
        var cliente = ExisteCliente();

        var desactivado = await _service.DesactivarAsync(7, CancellationToken.None);

        Assert.True(desactivado);
        Assert.False(cliente.Usuario.Activo);
    }

    [Fact]
    public async Task Desactivar_SiNoExiste_NoGuardaNada()
    {
        var desactivado = await _service.DesactivarAsync(99, CancellationToken.None);

        Assert.False(desactivado);
        _repository.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never());
    }

    private static RegistroRequest Registro()
    {
        return new RegistroRequest(" Ana@Correo.com ", "clave-segura", "Ana", "López", "Calle 5");
    }

    private Cliente ExisteCliente()
    {
        var cliente = new Cliente
        {
            Id = 7,
            Nombre = "Ana",
            Apellidos = "López",
            Direccion = "Calle 5",
            Usuario = new Usuario { Email = "ana@correo.com", PasswordHash = "hash", Rol = RolUsuario.Cliente }
        };
        _repository.Setup(r => r.BuscarActivoAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(cliente);
        return cliente;
    }
}
