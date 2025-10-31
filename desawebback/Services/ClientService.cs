using HelloApi.Models;
using HelloApi.Models.DTOs;
using HelloApi.Repositories;

namespace HelloApi.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public async Task<IEnumerable<ClientReadDto>> GetAllClientsAsync()
        {
            var clients = await _clientRepository.GetAllAsync();
            return clients.Select(MapToReadDto);
        }

        public async Task<ClientReadDto?> GetClientByIdAsync(int id)
        {
            var client = await _clientRepository.GetByIdAsync(id);
            return client == null ? null : MapToReadDto(client);
        }

        public async Task<ClientReadDto> CreateClientAsync(ClientCreateDto clientDto)
        {
            // Validar que el NIT no exista
            if (await _clientRepository.ExistsByNitAsync(clientDto.Nit))
            {
                throw new ArgumentException("A client with this NIT already exists.");
            }

            var client = new Client
            {
                FirstName = clientDto.FirstName,
                LastName = clientDto.LastName,
                Email = clientDto.Email,
                Nit = clientDto.Nit
            };

            var createdClient = await _clientRepository.CreateAsync(client);
            return MapToReadDto(createdClient);
        }

        public async Task<ClientReadDto?> UpdateClientAsync(int id, ClientUpdateDto clientDto)
        {
            // Validar que el NIT no exista en otro cliente
            if (await _clientRepository.ExistsByNitAsync(clientDto.Nit, id))
            {
                throw new ArgumentException("Another client with this NIT already exists.");
            }

            var client = new Client
            {
                FirstName = clientDto.FirstName,
                LastName = clientDto.LastName,
                Email = clientDto.Email,
                Nit = clientDto.Nit
            };

            var updatedClient = await _clientRepository.UpdateAsync(id, client);
            return updatedClient == null ? null : MapToReadDto(updatedClient);
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            return await _clientRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<ClientReadDto>> SearchClientsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllClientsAsync();

            var clients = await _clientRepository.SearchAsync(searchTerm);
            return clients.Select(MapToReadDto);
        }

        private static ClientReadDto MapToReadDto(Client client)
        {
            return new ClientReadDto
            {
                Id = client.Id,
                FirstName = client.FirstName,
                LastName = client.LastName,
                Email = client.Email,
                Nit = client.Nit,
                CreatedAt = client.CreatedAt,
                UpdatedAt = client.UpdatedAt,
                Invoices = client.Invoices?.Select(MapInvoiceToReadDto).ToList() ?? []
            };
        }

        private static InvoiceReadDto MapInvoiceToReadDto(Invoice invoice)
        {
            return new InvoiceReadDto
            {
                Id = invoice.Id,
                Serial = invoice.Serial,
                Number = invoice.Number,
                CreatedAt = invoice.CreatedAt,
                UpdatedAt = invoice.UpdatedAt,
                ClientId = invoice.ClientId,
                Details = invoice.Details?.Select(MapDetailToReadDto).ToList() ?? []
            };
        }

        private static DetailReadDto MapDetailToReadDto(Detail detail)
        {
            return new DetailReadDto
            {
                Id = detail.Id,
                StatusId = detail.StatusId,
                Price = detail.Price,
                Quantity = detail.Quantity,
                Total = detail.Total,
                CreatedAt = detail.CreatedAt,
                UpdatedAt = detail.UpdatedAt,
                InvoiceId = detail.InvoiceId,
                ProductId = detail.ProductId,
                Product = detail.Product == null ? null : new ProductReadDto
                {
                    Id = detail.Product.Id,
                    Name = detail.Product.Name,
                    CreatedAt = detail.Product.CreatedAt,
                    UpdatedAt = detail.Product.UpdatedAt
                }
            };
        }
    }
}