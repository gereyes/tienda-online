namespace TiendaOnline.Data;

// Lee los archivos de la carpeta database, que se incluyen al compilar este proyecto.
internal static class ScriptSql
{
    public static string Leer(string nombre)
    {
        using var stream = typeof(ScriptSql).Assembly.GetManifestResourceStream(nombre)
            ?? throw new FileNotFoundException($"No se encontró el script {nombre}.");
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}
