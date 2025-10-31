using HelloApi.Models;
using HelloApi.Models.DTOs;

namespace HelloApi.Services
{
    public interface IClientService
    {
        Task<IEnumerable<ClientReadDto>> GetAllClientsAsync();
        Task<ClientReadDto?> GetClientByIdAsync(int id);
        Task<ClientReadDto> CreateClientAsync(ClientCreateDto clientDto);
        Task<ClientReadDto?> UpdateClientAsync(int id, ClientUpdateDto clientDto);
        Task<bool> DeleteClientAsync(int id);
        Task<IEnumerable<ClientReadDto>> SearchClientsAsync(string searchTerm);
    }
}