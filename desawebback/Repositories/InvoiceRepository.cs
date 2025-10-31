using HelloApi.Models;
using MessageApi.Data;
using Microsoft.EntityFrameworkCore;

namespace HelloApi.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly AppDbContext _context;

        public InvoiceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Invoice>> GetAllAsync()
        {
            return await _context.Invoices
                .Include(i => i.Client)
                .Include(i => i.Details)
                    .ThenInclude(d => d.Product)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            return await _context.Invoices
                .Include(i => i.Client)
                .Include(i => i.Details)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Invoice> CreateAsync(Invoice invoice)
        {
            invoice.CreatedAt = DateTime.UtcNow;
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            return invoice;
        }

        public async Task<Invoice?> UpdateAsync(int id, Invoice invoice)
        {
            var existingInvoice = await _context.Invoices.FindAsync(id);
            if (existingInvoice == null)
                return null;

            existingInvoice.Serial = invoice.Serial;
            existingInvoice.Number = invoice.Number;
            existingInvoice.ClientId = invoice.ClientId;
            existingInvoice.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingInvoice;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null)
                return false;

            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Invoice>> GetByClientIdAsync(int clientId)
        {
            return await _context.Invoices
                .Where(i => i.ClientId == clientId)
                .Include(i => i.Details)
                    .ThenInclude(d => d.Product)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> ExistsBySerialAndNumberAsync(string serial, int number, int? excludeId = null)
        {
            var query = _context.Invoices.Where(i => i.Serial == serial && i.Number == number);
            
            if (excludeId.HasValue)
                query = query.Where(i => i.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Invoice>> SearchAsync(string searchTerm)
        {
            return await _context.Invoices
                .Where(i => i.Serial.Contains(searchTerm) ||
                           i.Number.ToString().Contains(searchTerm) ||
                           i.Client!.FirstName.Contains(searchTerm) ||
                           i.Client.LastName.Contains(searchTerm))
                .Include(i => i.Client)
                .Include(i => i.Details)
                    .ThenInclude(d => d.Product)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }
    }
}