using Microsoft.EntityFrameworkCore;
using TiendaOnline.Api.Documentacion;
using TiendaOnline.Api.Imagenes;
using TiendaOnline.Api.Seguridad;
using TiendaOnline.Business.Articulos;
using TiendaOnline.Business.Auth;
using TiendaOnline.Business.Catalogo;
using TiendaOnline.Business.Clientes;
using TiendaOnline.Business.Compras;
using TiendaOnline.Business.Tiendas;
using TiendaOnline.Data;
using TiendaOnline.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("TiendaOnline")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'TiendaOnline'.");

builder.Services.AddDbContext<TiendaDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddSingleton(new ConexionSql(connectionString));

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITiendaRepository, TiendaRepository>();
builder.Services.AddScoped<ITiendaService, TiendaService>();
builder.Services.AddScoped<IArticuloRepository, ArticuloRepository>();
builder.Services.AddScoped<IArticuloService, ArticuloService>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<ICatalogoRepository, CatalogoRepository>();
builder.Services.AddScoped<ICompraRepository, CompraRepository>();
builder.Services.AddScoped<ICompraService, CompraService>();
builder.Services.AddSingleton<IAlmacenDeImagenes, AlmacenDeImagenesEnDisco>();

builder.Services.AddSeguridad(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecurityTransformer>());

var app = builder.Build();

if (app.Configuration.GetValue<bool>("AplicarMigraciones"))
{
    await AplicarMigracionesAsync(app);
}

await CrearAdminInicialAsync(app);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Tienda Online"));
}

app.UseHttpsRedirection();
app.UseImagenes();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

static async Task AplicarMigracionesAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<TiendaDbContext>();
    await context.Database.MigrateAsync();
}

static async Task CrearAdminInicialAsync(WebApplication app)
{
    var email = app.Configuration["AdminInicial:Email"];
    var password = app.Configuration["AdminInicial:Password"];
    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
    {
        return;
    }

    using var scope = app.Services.CreateScope();
    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
    await authService.CrearAdminInicialAsync(email, password, CancellationToken.None);
}
