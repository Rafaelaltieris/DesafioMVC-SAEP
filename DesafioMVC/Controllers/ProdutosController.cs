using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DesafioMVC.Data;
using DesafioMVC.Models;
using Microsoft.AspNetCore.Authorization;

namespace DesafioMVC.Controllers
{
    [Authorize]
    public class ProdutosController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public ProdutosController(ApplicationDbContext ctx) => _ctx = ctx;

        // Listagem + busca
        public async Task<IActionResult> Index(string? q)
        {
            var query = _ctx.Produtos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(p => p.Nome.Contains(q) || (p.Categoria != null && p.Categoria.Contains(q)));
            }

            var data = await query.AsNoTracking().ToListAsync();
            return View(data);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Produto model)
        {
            if (!ModelState.IsValid) return View(model);
            _ctx.Add(model);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var p = await _ctx.Produtos.FindAsync(id);
            return p == null ? NotFound() : View(p);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Produto model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            _ctx.Update(model);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var p = await _ctx.Produtos.FindAsync(id);
            return p == null ? NotFound() : View(p);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var p = await _ctx.Produtos.FindAsync(id);
            if (p != null) { _ctx.Produtos.Remove(p); await _ctx.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var p = await _ctx.Produtos.FindAsync(id);
            return p == null ? NotFound() : View(p);
        }
    }

}
