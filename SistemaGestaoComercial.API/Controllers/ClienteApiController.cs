using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaGestaoComercial.Domain.Entities;
using SistemaGestaoComercial.Data.Context;

namespace SistemaGestaoComercial.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ClienteApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ClienteApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            return await _context.Clientes
                .Where(c => c.Ativo)
                .OrderBy(c => c.Nome)
                .ToListAsync();
        }

        // GET: api/ClienteApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null || !cliente.Ativo)
            {
                return NotFound(new { message = "Cliente não encontrado" });
            }

            return cliente;
        }

        // POST: api/ClienteApi
        [HttpPost]
        public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
        {
            if (await _context.Clientes.AnyAsync(c => c.CpfCnpj == cliente.CpfCnpj))
            {
                return BadRequest(new { message = "CPF/CNPJ já cadastrado" });
            }

            if (await _context.Clientes.AnyAsync(c => c.Email == cliente.Email))
            {
                return BadRequest(new { message = "Email já cadastrado" });
            }

            cliente.DataCadastro = DateTime.Now;
            cliente.Ativo = true;

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCliente), new { id = cliente.Id }, cliente);
        }

        // PUT: api/ClienteApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCliente(int id, Cliente cliente)
        {
            if (id != cliente.Id)
            {
                return BadRequest(new { message = "ID não corresponde" });
            }

            if (await _context.Clientes.AnyAsync(c => c.Email == cliente.Email && c.Id != id))
            {
                return BadRequest(new { message = "Email já utilizado por outro cliente" });
            }

            _context.Entry(cliente).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Clientes.Any(e => e.Id == id))
                {
                    return NotFound(new { message = "Cliente não encontrado" });
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/ClienteApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound(new { message = "Cliente não encontrado" });
            }

            cliente.Ativo = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cliente removido com sucesso" });
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.Id == id);
        }
    }
}