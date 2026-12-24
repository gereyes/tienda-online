namespace TiendaOnline.Business.Auth;

public interface IPasswordHasher
{
    string Hashear(string password);
    bool Verificar(string passwordHash, string password);
}
