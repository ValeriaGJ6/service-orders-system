using Microsoft.AspNetCore.Mvc;
using ServiceOrders.Application.Services;
using ServiceOrders.Domain.Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ServiceOrders.API.Controllers
{
    [Route("api/clients")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly ClienteService _clienteService;

        public ClientsController(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        // GET: api/clients
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Client>>> Get(
            [FromQuery] string? fullName = null,
            [FromQuery] string? documentNumber = null,
            [FromQuery] string? address = null,
            [FromQuery] string? phone = null)
        {
            var filter = new Client
            {
                FullName = fullName ?? string.Empty,
                DocumentNumber = documentNumber ?? string.Empty,
                Address = address ?? string.Empty,
                Phone = phone ?? string.Empty
            };

            IEnumerable<Client> clients;

            if (string.IsNullOrWhiteSpace(fullName) &&
                string.IsNullOrWhiteSpace(documentNumber) &&
                string.IsNullOrWhiteSpace(address) &&
                string.IsNullOrWhiteSpace(phone))
            {
                clients = await _clienteService.GetAllClientsAsync();
            }
            else
            {
                clients = await _clienteService.GetClientsByFilterAsync(filter);
            }

            if (!clients.Any())
                return NotFound();

            return Ok(clients);
        }

        // POST api/<ClientsController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ClientsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ClientsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
