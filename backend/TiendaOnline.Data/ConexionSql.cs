using Microsoft.Data.SqlClient;

namespace TiendaOnline.Data;

public class ConexionSql(string connectionString)
{
    public SqlConnection Crear()
    {
        return new SqlConnection(connectionString);
    }
}
