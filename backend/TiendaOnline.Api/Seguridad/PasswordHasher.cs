using Microsoft.AspNetCore.Identity;
using TiendaOnline.Entities;
using IPasswordHasher = TiendaOnline.Business.Auth.IPasswordHasher;

namespace TiendaOnline.Api.Seguridad;

/// <summary>Usa el algoritmo de ASP.NET Core Identity: PBKDF2 con una sal distinta por contraseña.</summary>
public class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<Usuario> _hasher = new();

    public string Hashear(string password)
    {
        return _hasher.HashPassword(null!, password);
    }

    public bool Verificar(string passwordHash, string password)
    {
        var resultado = _hasher.VerifyHashedPassword(null!, passwordHash, password);
        return resultado != PasswordVerificationResult.Failed;
    }
}
