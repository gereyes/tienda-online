using TiendaOnline.Business.Comun;
using TiendaOnline.Business.Tiendas;
using TiendaOnline.Entities;

namespace TiendaOnline.Business.Articulos;

public class ArticuloService(
    IArticuloRepository repository,
    ITiendaRepository tiendaRepository,
    IAlmacenDeImagenes almacen) : IArticuloService
{
    public async Task<IReadOnlyList<ArticuloResponse>> ListarAsync(CancellationToken cancellationToken)
    {
        var articulos = await repository.ListarActivosAsync(cancellationToken);
        return articulos.Select(ARespuesta).ToList();
    }

    public async Task<ArticuloResponse?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        var articulo = await repository.BuscarActivoAsync(id, cancellationToken);
        if (articulo is null)
        {
            return null;
        }

        return ARespuesta(articulo);
    }

    public async Task<ArticuloResponse?> CrearAsync(GuardarArticuloRequest request, CancellationToken cancellationToken)
    {
        var articulo = new Articulo
        {
            Codigo = NormalizarCodigo(request.Codigo),
            Nombre = request.Nombre.Trim(),
            Descripcion = request.Descripcion.Trim(),
            Precio = request.Precio
        };

        repository.Agregar(articulo);
        var guardado = await repository.GuardarCambiosAsync(cancellationToken);
        if (!guardado)
        {
            return null;
        }

        return ARespuesta(articulo);
    }

    public async Task<ResultadoOperacion> ActualizarAsync(int id, GuardarArticuloRequest request, CancellationToken cancellationToken)
    {
        var articulo = await repository.BuscarActivoAsync(id, cancellationToken);
        if (articulo is null)
        {
            return ResultadoOperacion.NoEncontrado;
        }

        articulo.Codigo = NormalizarCodigo(request.Codigo);
        articulo.Nombre = request.Nombre.Trim();
        articulo.Descripcion = request.Descripcion.Trim();
        articulo.Precio = request.Precio;

        var guardado = await repository.GuardarCambiosAsync(cancellationToken);
        if (!guardado)
        {
            return ResultadoOperacion.Conflicto;
        }

        return ResultadoOperacion.Ok;
    }

    public async Task<ResultadoOperacion> DesactivarAsync(int id, CancellationToken cancellationToken)
    {
        var articulo = await repository.BuscarActivoAsync(id, cancellationToken);
        if (articulo is null)
        {
            return ResultadoOperacion.NoEncontrado;
        }

        // No se borra: las compras anteriores todavía lo necesitan.
        articulo.Activo = false;
        await repository.GuardarCambiosAsync(cancellationToken);

        return ResultadoOperacion.Ok;
    }

    public async Task<ResultadoOperacion> CambiarImagenAsync(int id, Stream contenido, CancellationToken cancellationToken)
    {
        var articulo = await repository.BuscarActivoAsync(id, cancellationToken);
        if (articulo is null)
        {
            return ResultadoOperacion.NoEncontrado;
        }

        var extension = await FormatoDeImagen.DetectarExtensionAsync(contenido, cancellationToken);
        if (extension is null)
        {
            return ResultadoOperacion.DatosInvalidos;
        }

        var imagenAnterior = articulo.ImagenUrl;
        articulo.ImagenUrl = await almacen.GuardarAsync(contenido, extension, cancellationToken);
        await repository.GuardarCambiosAsync(cancellationToken);

        // La anterior se elimina al final: si algo falla antes, el artículo no se queda sin imagen.
        if (imagenAnterior is not null)
        {
            almacen.Eliminar(imagenAnterior);
        }

        return ResultadoOperacion.Ok;
    }

    public async Task<ResultadoOperacion> GuardarExistenciaAsync(int id, int tiendaId, int stock, CancellationToken cancellationToken)
    {
        var articulo = await repository.BuscarActivoAsync(id, cancellationToken);
        var tienda = await tiendaRepository.BuscarActivaAsync(tiendaId, cancellationToken);
        if (articulo is null || tienda is null)
        {
            return ResultadoOperacion.NoEncontrado;
        }

        var existencia = articulo.ArticulosTiendas.FirstOrDefault(at => at.TiendaId == tiendaId);
        if (existencia is null)
        {
            articulo.ArticulosTiendas.Add(new ArticuloTienda { ArticuloId = id, TiendaId = tiendaId, Stock = stock });
        }
        else
        {
            existencia.Stock = stock;
        }

        await repository.GuardarCambiosAsync(cancellationToken);

        return ResultadoOperacion.Ok;
    }

    public async Task<ResultadoOperacion> QuitarDeTiendaAsync(int id, int tiendaId, CancellationToken cancellationToken)
    {
        var articulo = await repository.BuscarActivoAsync(id, cancellationToken);
        var existencia = articulo?.ArticulosTiendas.FirstOrDefault(at => at.TiendaId == tiendaId);
        if (existencia is null)
        {
            return ResultadoOperacion.NoEncontrado;
        }

        var quitado = await repository.QuitarDeTiendaAsync(existencia, cancellationToken);
        if (!quitado)
        {
            return ResultadoOperacion.Conflicto;
        }

        return ResultadoOperacion.Ok;
    }

    private static string NormalizarCodigo(string codigo)
    {
        return codigo.Trim().ToUpperInvariant();
    }

    private static ArticuloResponse ARespuesta(Articulo articulo)
    {
        var existencias = articulo.ArticulosTiendas
            .Where(at => at.Tienda.Activo)
            .OrderBy(at => at.Tienda.Sucursal)
            .Select(at => new ExistenciaResponse(at.TiendaId, at.Tienda.Sucursal, at.Stock, at.Fecha))
            .ToList();

        return new ArticuloResponse(
            articulo.Id,
            articulo.Codigo,
            articulo.Nombre,
            articulo.Descripcion,
            articulo.Precio,
            articulo.ImagenUrl,
            existencias);
    }
}
