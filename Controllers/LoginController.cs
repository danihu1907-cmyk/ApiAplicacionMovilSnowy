using AReyes.DTO;
using AReyes.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AReyes.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;
        private readonly IJwtService _jwtService;//NUEVO

        public LoginController(ILoginService loginService, IJwtService jwtService)
        {
            _loginService = loginService;
            _jwtService = jwtService;//NUEVO

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            try
            {
                var usuario = await _loginService.LoginAsync(dto);

                // Generar token JWT para empleado/usuario
                var token = _jwtService.GenerateToken(
                    userId: usuario.UsuarioId,
                    email: usuario.NombreUsuario,
                    tipoUsuario: "Empleado",
                    nombre: usuario.NombreUsuario
                );

                return Ok(new 
                { 
                    Mensaje = "Login exitoso",
                    Token = token,
                    TipoUsuario = "Empleado",
                    Usuario = new
                    {
                        usuario.UsuarioId,
                        usuario.NombreUsuario
                    }
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                // Manejo genérico de errores
                return StatusCode(500, new { Mensaje = "Error interno", Detalle = ex.Message });
            }
        }
    }
}
