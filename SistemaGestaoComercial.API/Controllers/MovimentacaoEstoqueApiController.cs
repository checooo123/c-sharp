using Microsoft.AspNetCore.Mvc;
using SistemaGestaoComercial.Data.Context;
using System.ComponentModel.DataAnnotations;

namespace SistemaGestaoComercial.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimentacaoEstoqueApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MovimentacaoEstoqueApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/MovimentacaoEstoqueApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetMovimentacoes()
        {
            var movimentacoes = await _context.MovimentacoesEstoque
                .Include(m => m.Produto)
                .OrderByDescending(m => m.DataMovimentacao)
                .Select(m => new
                {
                    m.Id,
                    Produto = new
                    {
                        m.Produto.Id,
                        m.Produto.Nome,
                        m.Produto.Sku
                    },
                    m.TipoMovimentacao,
                    m.Quantidade,
                    m.DataMovimentacao,
                    m.Motivo,
                    m.Observacoes
                })
                .ToListAsync();

            return Ok(movimentacoes);
        }

        // POST: api/MovimentacaoEstoqueApi/entrada
        [HttpPost("entrada")]
        public async Task<ActionResult> EntradaEstoque(MovimentacaoDto dto)
        {
            var produto = await _context.Produtos.FindAsync(dto.ProdutoId);
            if (produto == null)
            {
                return NotFound(new { message = "Produto não encontrado" });
            }

            // Atualizar estoque
            produto.QuantidadeEstoque += dto.Quantidade;

            // Criar movimentação
            var movimentacao = new MovimentacaoEstoque
            {
                ProdutoId = dto.ProdutoId,
                TipoMovimentacao = "Entrada",
                Quantidade = dto.Quantidade,
                DataMovimentacao = DateTime.Now,
                Motivo = dto.Motivo,
                Observacoes = dto.Observacoes
            };

            _context.MovimentacoesEstoque.Add(movimentacao);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Entrada de estoque registrada com sucesso",
                novoEstoque = produto.QuantidadeEstoque
            });
        }

        // POST: api/MovimentacaoEstoqueApi/saida
        [HttpPost("saida")]
        public async Task<ActionResult> SaidaEstoque(MovimentacaoDto dto)
        {
            var produto = await _context.Produtos.FindAsync(dto.ProdutoId);
            if (produto == null)
            {
                return NotFound(new { message = "Produto não encontrado" });
            }

            // Verificar se há estoque suficiente
            if (produto.QuantidadeEstoque < dto.Quantidade)
            {
                return BadRequest(new
                {
                    message = "Estoque insuficiente",
                    estoqueAtual = produto.QuantidadeEstoque,
                    quantidadeSolicitada = dto.Quantidade
                });
            }

            // Atualizar estoque
            produto.QuantidadeEstoque -= dto.Quantidade;

            // Criar movimentação
            var movimentacao = new MovimentacaoEstoque
            {
                ProdutoId = dto.ProdutoId,
                TipoMovimentacao = "Saida",
                Quantidade = dto.Quantidade,
                DataMovimentacao = DateTime.Now,
                Motivo = dto.Motivo,
                Observacoes = dto.Observacoes
            };

            _context.MovimentacoesEstoque.Add(movimentacao);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Saída de estoque registrada com sucesso",
                novoEstoque = produto.QuantidadeEstoque,
                alertaEstoqueBaixo = produto.QuantidadeEstoque <= produto.EstoqueMinimo
            });
        }
    }

    public class MovimentacaoDto
    {
        [Required]
        public int ProdutoId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser maior que zero")]
        public int Quantidade { get; set; }

        [Required]
        public string Motivo { get; set; }

        public string Observacoes { get; set; }
    }
}