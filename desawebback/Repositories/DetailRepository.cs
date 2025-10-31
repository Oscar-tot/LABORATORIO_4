using HelloApi.Models;
using MessageApi.Data;
using Microsoft.EntityFrameworkCore;

namespace HelloApi.Repositories
{
    public class DetailRepository : IDetailRepository
    {
        private readonly AppDbContext _context;

        public DetailRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Detail>> GetAllAsync()
        {
            return await _context.Details
                .Include(d => d.Invoice)
                    .ThenInclude(i => i!.Client)
                .Include(d => d.Product)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();
        }

        public async Task<Detail?> GetByIdAsync(int id)
        {
            return await _context.Details
                .Include(d => d.Invoice)
                    .ThenInclude(i => i!.Client)
                .Include(d => d.Product)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Detail> CreateAsync(Detail detail)
        {
            detail.CreatedAt = DateTime.UtcNow;
            detail.Total = detail.Price * detail.Quantity;
            _context.Details.Add(detail);
            await _context.SaveChangesAsync();
            return detail;
        }

        public async Task<Detail?> UpdateAsync(int id, Detail detail)
        {
            var existingDetail = await _context.Details.FindAsync(id);
            if (existingDetail == null)
                return null;

            existingDetail.StatusId = detail.StatusId;
            existingDetail.Price = detail.Price;
            existingDetail.Quantity = detail.Quantity;
            existingDetail.Total = detail.Price * detail.Quantity;
            existingDetail.InvoiceId = detail.InvoiceId;
            existingDetail.ProductId = detail.ProductId;
            existingDetail.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingDetail;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var detail = await _context.Details.FindAsync(id);
            if (detail == null)
                return false;

            _context.Details.Remove(detail);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Detail>> GetByInvoiceIdAsync(int invoiceId)
        {
            return await _context.Details
                .Where(d => d.InvoiceId == invoiceId)
                .Include(d => d.Product)
                .OrderBy(d => d.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<Detail>> GetByProductIdAsync(int productId)
        {
            return await _context.Details
                .Where(d => d.ProductId == productId)
                .Include(d => d.Invoice)
                    .ThenInclude(i => i!.Client)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();
        }
    }
}