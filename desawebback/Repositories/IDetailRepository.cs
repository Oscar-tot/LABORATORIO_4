using HelloApi.Models;

namespace HelloApi.Repositories
{
    public interface IDetailRepository
    {
        Task<IEnumerable<Detail>> GetAllAsync();
        Task<Detail?> GetByIdAsync(int id);
        Task<Detail> CreateAsync(Detail detail);
        Task<Detail?> UpdateAsync(int id, Detail detail);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Detail>> GetByInvoiceIdAsync(int invoiceId);
        Task<IEnumerable<Detail>> GetByProductIdAsync(int productId);
    }
}