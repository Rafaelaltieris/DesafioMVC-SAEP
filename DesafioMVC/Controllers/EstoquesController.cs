using DesafioMVC.Data;
using DesafioMVC.Helpers;
using DesafioMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesafioMVC.Controllers
{
    [Authorize]
    public class EstoquesController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        private readonly UserManager<IdentityUser> _userMgr;

        public EstoquesController(ApplicationDbContext ctx, UserManager<IdentityUser> userMgr)
        {
            _ctx = ctx; _userMgr = userMgr;
        }

        // 4.1.1 listagem ordenada via algoritmo
        public async Task<IActionResult> Index()
        {
            var produtos = await _ctx.Produtos.AsNoTracking().ToListAsync();
            var ordenados = SortingHelper.BubbleSortByNome(produtos);
            return View(ordenados);
        }

        // GET: tela de movimentação
        public async Task<IActionResult> Movimentar(int id)
        {
            var produto = await _ctx.Produtos.FindAsync(id);
            if (produto == null) return NotFound();

            var vm = new Estoque
            {
                ProdutoId = id,
                DataMovimentacao = DateOnly.FromDateTime(DateTime.Now)
            };
            ViewBag.ProdutoNome = produto.Nome;
            return View(vm);
        }

        // POST: efetivar movimentação (entrada/saída) + checagem de mínimo
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Movimentar(Estoque vm)
        {
            var produto = await _ctx.Produtos.FindAsync(vm.ProdutoId);
            if (produto == null) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewBag.ProdutoNome = produto.Nome;
                return View(vm);
            }

            // Atualiza quantidade
            if (vm.Tipo == TipoMovimentacao.Entrada)
                produto.QuantidadeAtual += vm.Quantidade;
            else
            {
                // saída não pode negativar
                if (vm.Quantidade > produto.QuantidadeAtual)
                {
                    ModelState.AddModelError("", "Quantidade de saída maior que o estoque atual.");
                    ViewBag.ProdutoNome = produto.Nome;
                    return View(vm);
                }
                produto.QuantidadeAtual -= vm.Quantidade;
            }

            // rastreabilidade
            vm.ResponsavelUserName = User.Identity?.Name;
            vm.RegistradoEm = DateTime.UtcNow;

            vm.Id = 0;

            _ctx.Estoques.Add(vm);
            _ctx.Produtos.Update(produto);
            await _ctx.SaveChangesAsync();

            // alerta automático abaixo do mínimo (4.1.4)
            if (vm.Tipo == TipoMovimentacao.Saida && produto.QuantidadeAtual < produto.EstoqueMinimo)
            {
                TempData["AlertaMinimo"] = $"⚠️ Estoque abaixo do mínimo para o produto: {produto.Nome}";
            }

            return RedirectToAction(nameof(Index));
        }

        // Histórico por produto (extra útil)
        public async Task<IActionResult> Historico(int id)
        {
            var movs = await _ctx.Estoques
                .Where(m => m.ProdutoId == id)
                .OrderByDescending(m => m.RegistradoEm)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Produto = await _ctx.Produtos.FindAsync(id);
            return View(movs);
        }
    }
}
