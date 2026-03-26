using AReyes.DTO;
using AReyes.Services.Implementations;
using AReyes.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AReyes.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginClienteController : ControllerBase
    {
        private readonly ILoginClienteService _loginClienteService;
        private readonly IJwtService _jwtService; //NUEVO

        public LoginClienteController(ILoginClienteService loginClienteService, IJwtService jwtService)
        {
            _loginClienteService = loginClienteService;
            _jwtService = jwtService;
        }

        [HttpPost("loginCliente")]
        public async Task<IActionResult> Login([FromBody] LoginClienteDTO dto)
        {
            try
            {
                var cliente = await _loginClienteService.LoginAsync(dto);
                
                // Generar token JWT para cliente
                var token = _jwtService.GenerateToken(
                    userId: cliente.ClienteId,
                    email: cliente.Correo,
                    tipoUsuario: "Cliente",
                    nombre: cliente.NombreUsuario
                );

                return Ok(new 
                { 
                    Mensaje = "Login exitoso",
                    Token = token,
                    TipoUsuario = "Cliente",
                    Cliente = new
                    {
                        cliente.ClienteId,
                        cliente.NombreUsuario,
                        cliente.Correo,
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