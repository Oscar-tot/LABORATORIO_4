using HelloApi.Models;

namespace HelloApi.Repositories
{
    public interface IClientRepository
    {
        Task<IEnumerable<Client>> GetAllAsync();
        Task<Client?> GetByIdAsync(int id);
        Task<Client> CreateAsync(Client client);
        Task<Client?> UpdateAsync(int id, Client client);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByNitAsync(string nit, int? excludeId = null);
        Task<IEnumerable<Client>> SearchAsync(string searchTerm);
    }
}