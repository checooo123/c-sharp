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
            // Validar CPF/CNPJ único
            if (await _context.Clientes.AnyAsync(c => c.CpfCnpj == cliente.CpfCnpj))
            {
                return BadRequest(new { message = "CPF/CNPJ já cadastrado" });
            }

            // Validar Email único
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

            // Verificar duplicidade de email (exceto para o próprio cliente)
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
                if (!ClienteExists(id))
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

            // Soft delete
            cliente.Ativo = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cliente removido com sucesso" });
        }

        // GET: api/ClienteApi/search?term=joão
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Cliente>>> SearchClientes(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BadRequest(new { message = "Termo de busca é obrigatório" });
            }

            var clientes = await _context.Clientes
                .Where(c => c.Ativo && (
                    c.Nome.Contains(term) ||
                    c.Email.Contains(term) ||
                    c.CpfCnpj.Contains(term)))
                .OrderBy(c => c.Nome)
                .ToListAsync();

            return Ok(clientes);
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.Id == id);
        }
    }
}