using Microsoft.EntityFrameworkCore;
using TiendaOnline.Business.Tiendas;
using TiendaOnline.Data;
using TiendaOnline.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("TiendaOnline")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'TiendaOnline'.");

builder.Services.AddDbContext<TiendaDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<ITiendaRepository, TiendaRepository>();
builder.Services.AddScoped<ITiendaService, TiendaService>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
