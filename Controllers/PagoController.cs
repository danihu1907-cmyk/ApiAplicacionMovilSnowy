using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AReyes.Services.Interfaces;
using AReyes.DTO;

namespace AReyes.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagosController : ControllerBase
    {
        private readonly IPagoService _service;

        public PagosController(IPagoService service)
        {
            _service = service;
        }

        // GET: api/pagos
        [HttpGet]
        public async Task<IActionResult> GetPagos()
        {
            try
            {
                var pagos = await _service.GetAllAsync();
                return Ok(pagos);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { Mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = ex.Message });
            }
        }

        // GET: api/pagos/{id}
        [HttpGet("{pagoId}")]
        public async Task<IActionResult> GetPagoById(string pagoId)
        {
            try
            {
                var pago = await _service.GetByIdAsync(pagoId);
                return Ok(pago);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { Mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mensaje = ex.Message });
            }
        }

        // GET: api/pagos/folio/{folio}
        [HttpGet("folio/{folio}")]
        public async Task<IActionResult> GetPagoByFolio(string folio)
        {
            try
            {
                var pago = await _service.GetByFolioAsync(folio);
                return Ok(pago);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { Mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mensaje = ex.Message });
            }
        }

        // GET: api/pagos/mercadopago/{mercadoPagoId}
        [HttpGet("mercadopago/{mercadoPagoId}")]
        public async Task<IActionResult> GetPagoByMercadoPagoId(string mercadoPagoId)
        {
            try
            {
                var pago = await _service.GetByMercadoPagoIdAsync(mercadoPagoId);
                return Ok(pago);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { Mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mensaje = ex.Message });
            }
        }

        // POST: api/pagos/guardar
        [HttpPost("guardar")]
        public async Task<IActionResult> GuardarPago([FromBody] PagoDTO dto)
        {
            try
            {
                await _service.CreateAsync(dto);

                // Obtener el pago recién creado para devolver el folio
                var pagoGuardado = await _service.GetByMercadoPagoIdAsync(dto.MercadoPagoId);

                return Ok(new
                {
                    Mensaje = "Pago guardado exitosamente.",
                    folio = pagoGuardado?.Folio,
                    pagoId = pagoGuardado?.PagoId
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    mensaje = "Error al guardar el pago en la base de datos.",
                    detalles = ex.InnerException?.Message ?? ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // GET: api/pagos/ultimo/{email}
        [HttpGet("ultimo/{email}")]
        public async Task<IActionResult> GetUltimoPagoPorEmail(string email)
        {
            try
            {
                var pagos = await _service.GetAllAsync();

                // Buscar el pago más reciente de este email (último minuto)
                var pagoReciente = pagos
                    .Where(p => p.EmailCliente == email &&
                                p.FechaPago >= DateTime.Now.AddMinutes(-1))
                    .OrderByDescending(p => p.FechaPago)
                    .FirstOrDefault();

                if (pagoReciente == null)
                    return NotFound(new { mensaje = "No hay pagos recientes" });

                return Ok(pagoReciente);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = ex.Message });
            }
        }
    }
}