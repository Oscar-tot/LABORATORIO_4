using HelloApi.Models;

namespace HelloApi.Repositories
{
    public interface IInvoiceRepository
    {
        Task<IEnumerable<Invoice>> GetAllAsync();
        Task<Invoice?> GetByIdAsync(int id);
        Task<Invoice> CreateAsync(Invoice invoice);
        Task<Invoice?> UpdateAsync(int id, Invoice invoice);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Invoice>> GetByClientIdAsync(int clientId);
        Task<bool> ExistsBySerialAndNumberAsync(string serial, int number, int? excludeId = null);
        Task<IEnumerable<Invoice>> SearchAsync(string searchTerm);
    }
}