using System.Diagnostics;
using DesafioMVC.Data;
using DesafioMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesafioMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        private readonly UserManager<IdentityUser> _userMgr;

        public HomeController(ApplicationDbContext ctx, UserManager<IdentityUser> userMgr)
        {
            _ctx = ctx; _userMgr = userMgr;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public async Task<IActionResult> Dashboard()
        {
            var user = await _userMgr.GetUserAsync(User);
            var produtos = await _ctx.Produtos.AsNoTracking().ToListAsync();

            var abaixoMinimo = produtos
                .Where(p => p.QuantidadeAtual < p.EstoqueMinimo)
                .Select(p => p.Nome)
                .ToList();

            ViewBag.UserName = user?.UserName;
            ViewBag.AbaixoMinimo = abaixoMinimo;
            return View(produtos);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
