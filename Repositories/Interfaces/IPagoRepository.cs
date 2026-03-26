using AReyes.Models;

namespace AReyes.Repositories.Interfaces
{
    public interface IPagoRepository
    {
        Task<IEnumerable<PagoEntity>> GetAllAsync();
        Task<PagoEntity?> GetByIdAsync(string id);
        Task CreateAsync(PagoEntity pago);
        Task<PagoEntity?> GetByFolioAsync(string folio);
        Task<PagoEntity?> GetByMercadoPagoIdAsync(string mercadoPagoId);
    }
}