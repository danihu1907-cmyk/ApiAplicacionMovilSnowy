using System.Collections.Generic;
using System.Threading.Tasks;
using AReyes.Models;
using Areyes.BaseDedatos;
using AReyes.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AReyes.Repositories.Implementations
{
    public class PagoRepository : IPagoRepository
    {
        private readonly AbarrotesReyesContext _context;

        public PagoRepository(AbarrotesReyesContext context)
        {
            _context = context;
        }

        //Obtener todos los pagos
        public async Task<IEnumerable<PagoEntity>> GetAllAsync()
        {
            return await _context.Pagos
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();
        }

        //Obtener pago por ID
        public async Task<PagoEntity?> GetByIdAsync(string id)
        {
            return await _context.Pagos.FindAsync(id);
        }

        //Crear pago
        public async Task CreateAsync(PagoEntity pago)
        {
            await _context.Pagos.AddAsync(pago);
            await _context.SaveChangesAsync();
        }

        // 🔹 Obtener pago por Folio
        public async Task<PagoEntity?> GetByFolioAsync(string folio)
        {
            return await _context.Pagos
                .FirstOrDefaultAsync(p => p.Folio == folio);
        }

        // 🔹 Obtener pago por MercadoPagoId
        public async Task<PagoEntity?> GetByMercadoPagoIdAsync(string mercadoPagoId)
        {
            return await _context.Pagos
                .FirstOrDefaultAsync(p => p.MercadoPagoId == mercadoPagoId);
        }
    }
}