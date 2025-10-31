using HelloApi.Models.DTOs;
using HelloApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HelloApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        /// <summary>
        /// Get all clients
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientReadDto>>> GetAllClients()
        {
            try
            {
                var clients = await _clientService.GetAllClientsAsync();
                return Ok(clients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving clients.", error = ex.Message });
            }
        }

        /// <summary>
        /// Get client by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ClientReadDto>> GetClientById(int id)
        {
            try
            {
                var client = await _clientService.GetClientByIdAsync(id);
                if (client == null)
                    return NotFound(new { message = "Client not found." });

                return Ok(client);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the client.", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new client
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ClientReadDto>> CreateClient([FromBody] ClientCreateDto clientDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdClient = await _clientService.CreateClientAsync(clientDto);
                return CreatedAtAction(nameof(GetClientById), new { id = createdClient.Id }, createdClient);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the client.", error = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing client
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ClientReadDto>> UpdateClient(int id, [FromBody] ClientUpdateDto clientDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedClient = await _clientService.UpdateClientAsync(id, clientDto);
                if (updatedClient == null)
                    return NotFound(new { message = "Client not found." });

                return Ok(updatedClient);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the client.", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete a client
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            try
            {
                var deleted = await _clientService.DeleteClientAsync(id);
                if (!deleted)
                    return NotFound(new { message = "Client not found." });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the client.", error = ex.Message });
            }
        }

        /// <summary>
        /// Search clients by term
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ClientReadDto>>> SearchClients([FromQuery] string searchTerm = "")
        {
            try
            {
                var clients = await _clientService.SearchClientsAsync(searchTerm);
                return Ok(clients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while searching clients.", error = ex.Message });
            }
        }
    }
}