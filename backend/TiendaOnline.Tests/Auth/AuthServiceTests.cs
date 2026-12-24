using Moq;
using TiendaOnline.Business.Auth;
using TiendaOnline.Entities;

namespace TiendaOnline.Tests.Auth;

public class AuthServiceTests
{
    private readonly Mock<IUsuarioRepository> _repository = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<ITokenService> _tokens = new();
    private readonly AuthService _service;
    private Usuario? _agregado;

    public AuthServiceTests()
    {
        _hasher.Setup(h => h.Hashear(It.IsAny<string>())).Returns("hash");
        _hasher.Setup(h => h.Verificar("hash", "correcta")).Returns(true);
        _tokens.Setup(t => t.Generar(It.IsAny<Usuario>())).Returns(new TokenGenerado("token", DateTime.UtcNow));
        _service = new AuthService(_repository.Object, _hasher.Object, _tokens.Object);
    }

    [Fact]
    public async Task Registrar_CreaUnClienteConLaContrasenaHasheada()
    {
        AlAgregarResponder(true);

        var sesion = await _service.RegistrarClienteAsync(Registro(" Ana@Correo.com "), CancellationToken.None);

        Assert.Equal("token", sesion?.Token);
        Assert.NotNull(_agregado);
        Assert.Equal("ana@correo.com", _agregado.Email);
        Assert.Equal("hash", _agregado.PasswordHash);
        Assert.Equal(RolUsuario.Cliente, _agregado.Rol);
        Assert.Equal("Ana", _agregado.Cliente?.Nombre);
    }

    [Fact]
    public async Task Registrar_ConCorreoRepetido_NoIniciaSesion()
    {
        AlAgregarResponder(false);

        var sesion = await _service.RegistrarClienteAsync(Registro("ana@correo.com"), CancellationToken.None);

        Assert.Null(sesion);
        _tokens.Verify(t => t.Generar(It.IsAny<Usuario>()), Times.Never());
    }

    [Fact]
    public async Task Login_ConDatosCorrectos_DevuelveElToken()
    {
        ExisteUsuario(activo: true);

        var sesion = await _service.LoginAsync(new LoginRequest("ANA@correo.com", "correcta"), CancellationToken.None);

        Assert.Equal("token", sesion?.Token);
        Assert.Equal("Cliente", sesion?.Rol);
    }

    [Fact]
    public async Task Login_ConContrasenaIncorrecta_EsRechazado()
    {
        ExisteUsuario(activo: true);

        var sesion = await _service.LoginAsync(new LoginRequest("ana@correo.com", "otra"), CancellationToken.None);

        Assert.Null(sesion);
    }

    [Fact]
    public async Task Login_ConUsuarioInactivo_EsRechazado()
    {
        ExisteUsuario(activo: false);

        var sesion = await _service.LoginAsync(new LoginRequest("ana@correo.com", "correcta"), CancellationToken.None);

        Assert.Null(sesion);
    }

    [Fact]
    public async Task Login_ConCorreoInexistente_EsRechazado()
    {
        var sesion = await _service.LoginAsync(new LoginRequest("nadie@correo.com", "correcta"), CancellationToken.None);

        Assert.Null(sesion);
    }

    [Fact]
    public async Task CrearAdminInicial_SiNoHayAdmin_LoCreaSinDatosDeCliente()
    {
        AlAgregarResponder(true);

        await _service.CrearAdminInicialAsync("admin@tienda.com", "correcta", CancellationToken.None);

        Assert.Equal(RolUsuario.Admin, _agregado?.Rol);
        Assert.Null(_agregado?.Cliente);
    }

    [Fact]
    public async Task CrearAdminInicial_SiYaHayAdmin_NoHaceNada()
    {
        _repository.Setup(r => r.ExisteAdminAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await _service.CrearAdminInicialAsync("admin@tienda.com", "correcta", CancellationToken.None);

        _repository.Verify(r => r.AgregarAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    private static RegistroRequest Registro(string email)
    {
        return new RegistroRequest(email, "correcta", "Ana", "López", "Calle 5");
    }

    private void AlAgregarResponder(bool agregado)
    {
        _repository.Setup(r => r.AgregarAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()))
            .Callback<Usuario, CancellationToken>((usuario, _) => _agregado = usuario)
            .ReturnsAsync(agregado);
    }

    private void ExisteUsuario(bool activo)
    {
        var usuario = new Usuario
        {
            Id = 2,
            Email = "ana@correo.com",
            PasswordHash = "hash",
            Rol = RolUsuario.Cliente,
            Activo = activo
        };
        _repository.Setup(r => r.BuscarPorEmailAsync("ana@correo.com", It.IsAny<CancellationToken>())).ReturnsAsync(usuario);
    }
}
