using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaGestaoComercial.Data.Context;
using SistemaGestaoComercial.Domain.Entities;

namespace SistemaGestaoComercial.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProdutoApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ProdutoApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetProdutos()
        {
            var produtos = await _context.Produtos
                .Include(p => p.Fornecedor)
                .Where(p => p.Ativo)
                .OrderBy(p => p.Nome)
                .Select(p => new
                {
                    p.Id,
                    p.Sku,
                    p.Nome,
                    p.Descricao,
                    p.PrecoCompra,
                    p.PrecoVenda,
                    p.QuantidadeEstoque,
                    p.EstoqueMinimo,
                    p.Categoria,
                    Fornecedor = p.Fornecedor != null ? new { p.Fornecedor.Id, p.Fornecedor.NomeFantasia } : null,
                    EstoqueStatus = p.QuantidadeEstoque <= p.EstoqueMinimo ? "Baixo" : "Normal"
                })
                .ToListAsync();
            return Ok(produtos);
        }

        // ... (Restante do código do ProdutoApiController que você já tinha)
    }
}