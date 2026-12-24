namespace TiendaOnline.Business.Auth;

public static class Correo
{
    public static string Normalizar(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
