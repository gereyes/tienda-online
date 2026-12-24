using System.ComponentModel.DataAnnotations;

namespace TiendaOnline.Business.Auth;

public record RegistroRequest(
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password,
    [Required, StringLength(100)] string Nombre,
    [Required, StringLength(150)] string Apellidos,
    [Required, StringLength(300)] string Direccion);

public record LoginRequest(
    [Required, StringLength(256)] string Email,
    [Required, StringLength(100)] string Password);

/// <summary>Lo que recibe el usuario al registrarse o iniciar sesión.</summary>
public record SesionResponse(string Token, DateTime ExpiraEn, string Email, string Rol);

public record TokenGenerado(string Valor, DateTime ExpiraEn);
