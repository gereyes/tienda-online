namespace TiendaOnline.Business.Articulos;

public interface IAlmacenDeImagenes
{
    Task<string> GuardarAsync(Stream contenido, string extension, CancellationToken cancellationToken);

    void Eliminar(string imagenUrl);
}
