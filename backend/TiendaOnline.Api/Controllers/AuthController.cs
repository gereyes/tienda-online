using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TiendaOnline.Api.Seguridad;
using TiendaOnline.Business.Auth;

namespace TiendaOnline.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
[EnableRateLimiting(SeguridadExtensions.LimiteDeAutenticacion)]
public class AuthController(IAuthService service) : ControllerBase
{
    [HttpPost("registro")]
    [ProducesResponseType<SesionResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<SesionResponse>> Registrar(RegistroRequest request, CancellationToken cancellationToken)
    {
        var sesion = await service.RegistrarClienteAsync(request, cancellationToken);
        if (sesion is null)
        {
            return Problem(title: "El correo ya está registrado.", statusCode: StatusCodes.Status409Conflict);
        }

        return StatusCode(StatusCodes.Status201Created, sesion);
    }

    [HttpPost("login")]
    public async Task<ActionResult<SesionResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var sesion = await service.LoginAsync(request, cancellationToken);
        if (sesion is null)
        {
            // Mismo mensaje en todos los casos, para no revelar qué dato falló.
            return Problem(title: "Correo o contraseña incorrectos.", statusCode: StatusCodes.Status401Unauthorized);
        }

        return Ok(sesion);
    }
}
