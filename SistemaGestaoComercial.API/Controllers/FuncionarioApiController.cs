// ====================================
// FuncionarioApiController.cs
// ====================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaGestaoComercial.Domain.Entities;
using SistemaGestaoComercial.Data.Context;

namespace SistemaGestaoComercial.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionarioApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FuncionarioApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/FuncionarioApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Funcionario>>> GetFuncionarios()
        {
            return await _context.Funcionarios
                .Where(f => f.Ativo)
                .OrderBy(f => f.Nome)
                .ToListAsync();
        }

        // GET: api/FuncionarioApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Funcionario>> GetFuncionario(int id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);

            if (funcionario == null || !funcionario.Ativo)
            {
                return NotFound(new { message = "Funcionário não encontrado" });
            }

            return funcionario;
        }

        // POST: api/FuncionarioApi
        [HttpPost]
        public async Task<ActionResult<Funcionario>> PostFuncionario(Funcionario funcionario)
        {
            if (await _context.Funcionarios.AnyAsync(f => f.Cpf == funcionario.Cpf))
            {
                return BadRequest(new { message = "CPF já cadastrado" });
            }

            if (await _context.Funcionarios.AnyAsync(f => f.Email == funcionario.Email))
            {
                return BadRequest(new { message = "Email já cadastrado" });
            }

            funcionario.DataAdmissao = DateTime.Now;
            funcionario.Ativo = true;
            _context.Funcionarios.Add(funcionario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFuncionario), new { id = funcionario.Id }, funcionario);
        }

        // PUT: api/FuncionarioApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFuncionario(int id, Funcionario funcionario)
        {
            if (id != funcionario.Id)
            {
                return BadRequest(new { message = "ID não corresponde" });
            }

            if (await _context.Funcionarios.AnyAsync(f => f.Email == funcionario.Email && f.Id != id))
            {
                return BadRequest(new { message = "Email já utilizado por outro funcionário" });
            }

            _context.Entry(funcionario).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FuncionarioExists(id))
                {
                    return NotFound(new { message = "Funcionário não encontrado" });
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/FuncionarioApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFuncionario(int id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);
            if (funcionario == null)
            {
                return NotFound(new { message = "Funcionário não encontrado" });
            }

            // Regra de negócio: não permitir exclusão se houver pedidos vinculados
            var temPedidos = await _context.Pedidos.AnyAsync(p => p.FuncionarioId == id);
            if (temPedidos)
            {
                return BadRequest(new { message = "Funcionário não pode ser removido pois possui pedidos vinculados" });
            }

            // Soft delete
            funcionario.Ativo = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Funcionário removido com sucesso" });
        }

        private bool FuncionarioExists(int id)
        {
            return _context.Funcionarios.Any(e => e.Id == id && e.Ativo);
        }
    }
}