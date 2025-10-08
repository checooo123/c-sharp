// ====================================
// PedidoApiController.cs
// ====================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaGestaoComercial.Domain.Entities;
using SistemaGestaoComercial.Data.Context;
using System.ComponentModel.DataAnnotations;

namespace SistemaGestaoComercial.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PedidoApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/PedidoApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetPedidos()
        {
            return await _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Funcionario)
                .OrderByDescending(p => p.DataPedido)
                .Select(p => new {
                    p.Id,
                    p.DataPedido,
                    Cliente = p.Cliente.Nome,
                    Funcionario = p.Funcionario.Nome,
                    p.ValorTotal,
                    p.Status
                })
                .ToListAsync();
        }

        // GET: api/PedidoApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetPedido(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Funcionario)
                .Include(p => p.ItensPedido)
                    .ThenInclude(i => i.Produto)
                .Where(p => p.Id == id)
                .Select(p => new {
                    p.Id,
                    p.DataPedido,
                    p.Status,
                    p.ValorTotal,
                    Cliente = new { p.Cliente.Id, p.Cliente.Nome, p.Cliente.CpfCnpj },
                    Funcionario = new { p.Funcionario.Id, p.Funcionario.Nome },
                    Itens = p.ItensPedido.Select(i => new {
                        i.ProdutoId,
                        ProdutoNome = i.Produto.Nome,
                        i.Produto.Sku,
                        i.Quantidade,
                        i.PrecoUnitario,
                        Subtotal = i.Quantidade * i.PrecoUnitario
                    })
                })
                .FirstOrDefaultAsync();

            if (pedido == null)
            {
                return NotFound(new { message = "Pedido não encontrado" });
            }

            return Ok(pedido);
        }

        // POST: api/PedidoApi
        [HttpPost]
        public async Task<ActionResult<Pedido>> PostPedido(PedidoDto pedidoDto)
        {
            // Inicia uma transação para garantir a consistência
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var cliente = await _context.Clientes.FindAsync(pedidoDto.ClienteId);
                if (cliente == null || !cliente.Ativo)
                    return BadRequest(new { message = "Cliente inválido ou inativo." });

                var funcionario = await _context.Funcionarios.FindAsync(pedidoDto.FuncionarioId);
                if (funcionario == null || !funcionario.Ativo)
                    return BadRequest(new { message = "Funcionário inválido ou inativo." });

                var pedido = new Pedido
                {
                    ClienteId = pedidoDto.ClienteId,
                    FuncionarioId = pedidoDto.FuncionarioId,
                    DataPedido = DateTime.Now,
                    Status = "Pendente",
                    ItensPedido = new List<ItemPedido>()
                };

                decimal valorTotal = 0;

                foreach (var itemDto in pedidoDto.Itens)
                {
                    var produto = await _context.Produtos.FindAsync(itemDto.ProdutoId);
                    if (produto == null || !produto.Ativo)
                        throw new Exception($"Produto com ID {itemDto.ProdutoId} não encontrado ou inativo.");

                    if (produto.QuantidadeEstoque < itemDto.Quantidade)
                        throw new Exception($"Estoque insuficiente para o produto '{produto.Nome}'. Disponível: {produto.QuantidadeEstoque}");

                    // Baixa no estoque
                    produto.QuantidadeEstoque -= itemDto.Quantidade;

                    // Cria movimentação de estoque
                    var movimentacao = new MovimentacaoEstoque
                    {
                        ProdutoId = produto.Id,
                        TipoMovimentacao = "Saida",
                        Quantidade = itemDto.Quantidade,
                        DataMovimentacao = DateTime.Now,
                        Motivo = $"Venda - Pedido #{pedido.Id}"
                    };
                    _context.MovimentacoesEstoque.Add(movimentacao);

                    var itemPedido = new ItemPedido
                    {
                        Pedido = pedido,
                        ProdutoId = itemDto.ProdutoId,
                        Quantidade = itemDto.Quantidade,
                        PrecoUnitario = produto.PrecoVenda // Usar o preço do cadastro para garantir
                    };

                    valorTotal += itemPedido.Quantidade * itemPedido.PrecoUnitario;
                    pedido.ItensPedido.Add(itemPedido);
                }

                pedido.ValorTotal = valorTotal;
                _context.Pedidos.Add(pedido);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return CreatedAtAction(nameof(GetPedido), new { id = pedido.Id }, pedido);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = "Falha ao criar o pedido.", error = ex.Message });
            }
        }
    }

    // --- DTOs para o Pedido ---

    public class PedidoDto
    {
        [Required]
        public int ClienteId { get; set; }
        [Required]
        public int FuncionarioId { get; set; }
        [Required]
        [MinLength(1)]
        public List<ItemPedidoDto> Itens { get; set; }
    }

    public class ItemPedidoDto
    {
        [Required]
        public int ProdutoId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantidade { get; set; }
    }
}