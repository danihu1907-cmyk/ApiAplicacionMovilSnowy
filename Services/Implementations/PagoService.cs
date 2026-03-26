using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AReyes.Models;
using AReyes.DTO;
using AReyes.Services.Interfaces;
using AReyes.Repositories.Interfaces;
using System.Linq;

namespace AReyes.Services.Implementations
{
    public class PagoService : IPagoService
    {
        private readonly IPagoRepository _repo;

        public PagoService(IPagoRepository repo)
        {
            _repo = repo;
        }

        // GET → Obtener todos los pagos
        public async Task<IEnumerable<PagoEntity>> GetAllAsync()
        {
            try
            {
                var pagos = await _repo.GetAllAsync();

                if (pagos == null || !pagos.Any())
                {
                    throw new InvalidOperationException("No hay pagos registrados.");
                }

                return pagos;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener los pagos: {ex.Message}", ex);
            }
        }

        // GET → Obtener un pago por ID
        public async Task<PagoEntity?> GetByIdAsync(string pagoId)
        {
            if (string.IsNullOrWhiteSpace(pagoId))
                throw new ArgumentException("El ID es obligatorio");

            var pago = await _repo.GetByIdAsync(pagoId);

            if (pago == null)
                throw new InvalidOperationException("Pago no encontrado");

            return pago;
        }

        // GET → Obtener un pago por Folio
        public async Task<PagoEntity?> GetByFolioAsync(string folio)
        {
            if (string.IsNullOrWhiteSpace(folio))
                throw new ArgumentException("El folio es obligatorio");

            var pago = await _repo.GetByFolioAsync(folio);

            if (pago == null)
                throw new InvalidOperationException("Pago no encontrado con ese folio");

            return pago;
        }

        // GET → Obtener un pago por MercadoPagoId
        public async Task<PagoEntity?> GetByMercadoPagoIdAsync(string mercadoPagoId)
        {
            if (string.IsNullOrWhiteSpace(mercadoPagoId))
                throw new ArgumentException("El ID de Mercado Pago es obligatorio");

            var pago = await _repo.GetByMercadoPagoIdAsync(mercadoPagoId);

            if (pago == null)
                throw new InvalidOperationException("Pago no encontrado con ese ID de Mercado Pago");

            return pago;
        }

        // POST → Crear un nuevo pago
        public async Task CreateAsync(PagoDTO dto)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(dto.MercadoPagoId))
                throw new ArgumentException("El ID de Mercado Pago es obligatorio.");

            if (dto.MontoTotal <= 0)
                throw new ArgumentException("El monto debe ser mayor a cero.");

            if (string.IsNullOrWhiteSpace(dto.Estado))
                throw new ArgumentException("El estado del pago es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.Moneda))
                throw new ArgumentException("La moneda es obligatoria.");

            if (dto.Moneda.Length != 3)
                throw new ArgumentException("La moneda debe tener 3 caracteres (ISO 4217).");

            // Normalización
            dto.MercadoPagoId = dto.MercadoPagoId.Trim();
            dto.Estado = dto.Estado.Trim().ToLowerInvariant();
            dto.Moneda = dto.Moneda.Trim().ToUpperInvariant();

            // Validar que el estado sea válido
            var estadosValidos = new[] { "approved", "pending", "rejected", "cancelled" };
            if (!estadosValidos.Contains(dto.Estado))
                throw new ArgumentException("El estado debe ser: approved, pending, rejected o cancelled.");

            // Validar que el pago no exista (evitar duplicados)
            var pagoExistente = await _repo.GetByMercadoPagoIdAsync(dto.MercadoPagoId);
            if (pagoExistente != null)
                throw new ArgumentException("Este pago ya está registrado en el sistema.");

            // Generar folio único
            var folio = GenerarFolio();

            // Mapear DTO → Entidad
            var pago = new PagoEntity
            {
                MercadoPagoId = dto.MercadoPagoId,
                Folio = folio,
                MontoTotal = dto.MontoTotal,
                Moneda = dto.Moneda,
                Estado = dto.Estado,
                MetodoPago = dto.MetodoPago?.Trim(),
                UltimosDigitos = dto.UltimosDigitos?.Trim() ?? "",
                EmailCliente = dto.EmailCliente?.Trim(),
                NombreCliente = dto.NombreCliente?.Trim(),
                DireccionEnvio = dto.DireccionEnvio?.Trim(),
                FechaPago = DateTime.Now
            };

            // Guardar en la base
            await _repo.CreateAsync(pago);
        }

        // Método auxiliar para generar folio único
        private string GenerarFolio()
        {
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            return $"ORD-{timestamp}-{random}";
        }
    }
}