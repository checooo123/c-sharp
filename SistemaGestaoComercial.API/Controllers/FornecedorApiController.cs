
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaGestaoComercial.Domain.Entities;
using SistemaGestaoComercial.Data.Context;

namespace SistemaGestaoComercial.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FornecedorApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FornecedorApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/FornecedorApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Fornecedor>>> GetFornecedores()
        {
            return await _context.Fornecedores
                .Where(f => f.Ativo)
                .OrderBy(f => f.NomeFantasia)
                .ToListAsync();
        }

        // GET: api/FornecedorApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Fornecedor>> GetFornecedor(int id)
        {
            var fornecedor = await _context.Fornecedores.FindAsync(id);

            if (fornecedor == null || !fornecedor.Ativo)
            {
                return NotFound(new { message = "Fornecedor não encontrado" });
            }

            return fornecedor;
        }

        // POST: api/FornecedorApi
        [HttpPost]
        public async Task<ActionResult<Fornecedor>> PostFornecedor(Fornecedor fornecedor)
        {
            if (await _context.Fornecedores.AnyAsync(f => f.Cnpj == fornecedor.Cnpj))
            {
                return BadRequest(new { message = "CNPJ já cadastrado" });
            }

            if (await _context.Fornecedores.AnyAsync(f => f.Email == fornecedor.Email))
            {
                return BadRequest(new { message = "Email já cadastrado" });
            }

            fornecedor.Ativo = true;
            _context.Fornecedores.Add(fornecedor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFornecedor), new { id = fornecedor.Id }, fornecedor);
        }

        // PUT: api/FornecedorApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFornecedor(int id, Fornecedor fornecedor)
        {
            if (id != fornecedor.Id)
            {
                return BadRequest(new { message = "ID não corresponde" });
            }

            if (await _context.Fornecedores.AnyAsync(f => f.Cnpj == fornecedor.Cnpj && f.Id != id))
            {
                return BadRequest(new { message = "CNPJ já utilizado por outro fornecedor" });
            }

            if (await _context.Fornecedores.AnyAsync(f => f.Email == fornecedor.Email && f.Id != id))
            {
                return BadRequest(new { message = "Email já utilizado por outro fornecedor" });
            }

            _context.Entry(fornecedor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FornecedorExists(id))
                {
                    return NotFound(new { message = "Fornecedor não encontrado" });
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/FornecedorApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFornecedor(int id)
        {
            var fornecedor = await _context.Fornecedores.FindAsync(id);
            if (fornecedor == null)
            {
                return NotFound(new { message = "Fornecedor não encontrado" });
            }

            // Regra de negócio: não permitir exclusão se houver produtos vinculados
            var temProdutos = await _context.Produtos.AnyAsync(p => p.FornecedorId == id && p.Ativo);
            if (temProdutos)
            {
                return BadRequest(new { message = "Fornecedor não pode ser removido pois possui produtos ativos vinculados" });
            }

            // Soft delete
            fornecedor.Ativo = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Fornecedor removido com sucesso" });
        }

        private bool FornecedorExists(int id)
        {
            return _context.Fornecedores.Any(e => e.Id == id && e.Ativo);
        }
    }
}