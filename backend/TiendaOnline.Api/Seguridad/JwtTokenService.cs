using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TiendaOnline.Business.Auth;
using TiendaOnline.Entities;

namespace TiendaOnline.Api.Seguridad;

public class JwtTokenService(IOptions<JwtOptions> options) : ITokenService
{
    private readonly JwtOptions _options = options.Value;

    public TokenGenerado Generar(Usuario usuario)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Email),
            new(ClaimsPersonalizados.Rol, usuario.Rol.ToString())
        };

        if (usuario.Cliente is not null)
        {
            claims.Add(new Claim(ClaimsPersonalizados.ClienteId, usuario.Cliente.Id.ToString()));
        }

        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Clave));
        var expiraEn = DateTime.UtcNow.AddMinutes(_options.MinutosDeVigencia);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _options.Emisor,
            Audience = _options.Audiencia,
            Expires = expiraEn,
            SigningCredentials = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256)
        });

        return new TokenGenerado(token, expiraEn);
    }
}
