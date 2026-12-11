using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Zapateria.DTOs;
using Zapateria.Services;

namespace Zapateria.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IValidator<LoginDto> _loginValidator;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;

    public AuthController(
        IValidator<LoginDto> loginValidator,
        ITokenService tokenService,
        IConfiguration configuration)
    {
        _loginValidator = loginValidator;
        _tokenService = tokenService;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login(LoginDto dto)
    {
        var validation = await _loginValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        if (dto.User != _configuration["Auth:User"] || dto.Password != _configuration["Auth:Password"])
        {
            return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos." });
        }

        return Ok(new TokenDto { Token = _tokenService.CreateToken(dto.User) });
    }
}
