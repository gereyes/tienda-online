using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace TiendaOnline.Data;

internal static class ErroresDeSqlServer
{
    private const int IndiceUnicoRepetido = 2601;
    private const int RestriccionUnicaRepetida = 2627;
    private const int ReferenciaEnUso = 547;

    public static bool EsValorRepetido(DbUpdateException excepcion)
    {
        return excepcion.InnerException is SqlException { Number: IndiceUnicoRepetido or RestriccionUnicaRepetida };
    }

    public static bool EsReferenciaEnUso(DbUpdateException excepcion)
    {
        return excepcion.InnerException is SqlException { Number: ReferenciaEnUso };
    }
}
