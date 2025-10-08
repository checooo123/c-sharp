using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaGestaoComercial.Data.Context;

namespace SistemaGestaoComercial.Web.Controllers
{
    [Authorize]
    public class ProdutoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProdutoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Produto
        public async Task<IActionResult> Index()
        {
            var produtos = await _context.Produtos
                .Include(p => p.Fornecedor)
                .Where(p => p.Ativo)
                .OrderBy(p => p.Nome)
                .ToListAsync();
            return View(produtos);
        }

        // GET: Produto/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produto = await _context.Produtos
                .Include(p => p.Fornecedor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            return View(produto);
        }

        // GET: Produto/Create
        public IActionResult Create()
        {
            ViewData["FornecedorId"] = new SelectList(_context.Fornecedores.Where(f => f.Ativo), "Id", "NomeFantasia");
            return View();
        }

        // POST: Produto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Sku,Nome,Descricao,PrecoCompra,PrecoVenda,QuantidadeEstoque,EstoqueMinimo,Categoria,FornecedorId")] Produto produto)
        {
            if (ModelState.IsValid)
            {
                // Verificar SKU único
                if (await _context.Produtos.AnyAsync(p => p.Sku == produto.Sku))
                {
                    ModelState.AddModelError("Sku", "SKU já cadastrado no sistema.");
                    ViewData["FornecedorId"] = new SelectList(_context.Fornecedores.Where(f => f.Ativo), "Id", "NomeFantasia", produto.FornecedorId);
                    return View(produto);
                }

                produto.Ativo = true;
                _context.Add(produto);
                await _context.SaveChangesAsync();

                // Criar movimentação inicial de estoque
                if (produto.QuantidadeEstoque > 0)
                {
                    var movimentacao = new MovimentacaoEstoque
                    {
                        ProdutoId = produto.Id,
                        TipoMovimentacao = "Entrada",
                        Quantidade = produto.QuantidadeEstoque,
                        DataMovimentacao = DateTime.Now,
                        Motivo = "Cadastro inicial",
                        Observacoes = "Estoque inicial do produto"
                    };
                    _context.MovimentacoesEstoque.Add(movimentacao);
                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = "Produto cadastrado com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["FornecedorId"] = new SelectList(_context.Fornecedores.Where(f => f.Ativo), "Id", "NomeFantasia", produto.FornecedorId);
            return View(produto);
        }

        // GET: Produto/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
            {
                return NotFound();
            }

            ViewData["FornecedorId"] = new SelectList(_context.Fornecedores.Where(f => f.Ativo), "Id", "NomeFantasia", produto.FornecedorId);
            return View(produto);
        }

        // POST: Produto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Sku,Nome,Descricao,PrecoCompra,PrecoVenda,QuantidadeEstoque,EstoqueMinimo,Categoria,FornecedorId,Ativo")] Produto produto)
        {
            if (id != produto.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar SKU único (exceto para o próprio produto)
                    if (await _context.Produtos.AnyAsync(p => p.Sku == produto.Sku && p.Id != id))
                    {
                        ModelState.AddModelError("Sku", "SKU já utilizado por outro produto.");
                        ViewData["FornecedorId"] = new SelectList(_context.Fornecedores.Where(f => f.Ativo), "Id", "NomeFantasia", produto.FornecedorId);
                        return View(produto);
                    }

                    _context.Update(produto);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Produto atualizado com sucesso!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProdutoExists(produto.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["FornecedorId"] = new SelectList(_context.Fornecedores.Where(f => f.Ativo), "Id", "NomeFantasia", produto.FornecedorId);
            return View(produto);
        }

        // GET: Produto/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produto = await _context.Produtos
                .Include(p => p.Fornecedor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            return View(produto);
        }

        // POST: Produto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto != null)
            {
                // Soft delete
                produto.Ativo = false;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Produto removido com sucesso!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProdutoExists(int id)
        {
            return _context.Produtos.Any(e => e.Id == id);
        }
    }
}