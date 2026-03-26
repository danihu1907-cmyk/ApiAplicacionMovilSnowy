using System.Collections.Generic;
using System.Threading.Tasks;
using AReyes.Models;
using AReyes.DTO;

namespace AReyes.Services.Interfaces
{
    public interface IPagoService
    {
        // GET → Obtener todos los pagos
        Task<IEnumerable<PagoEntity>> GetAllAsync();

        // GET → Obtener un pago por ID
        Task<PagoEntity?> GetByIdAsync(string id);

        // POST → Crear un nuevo pago
        Task CreateAsync(PagoDTO pago);

        // GET → Obtener un pago por Folio
        Task<PagoEntity?> GetByFolioAsync(string folio);

        // GET → Obtener un pago por MercadoPagoId
        Task<PagoEntity?> GetByMercadoPagoIdAsync(string mercadoPagoId);
    }
}