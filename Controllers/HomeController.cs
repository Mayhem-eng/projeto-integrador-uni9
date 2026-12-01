using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Pizzaria.Data;
using Pizzaria.Models;
using Pizzaria.ViewModels;

namespace Pizzaria.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProdutoRepositorio _produtos;
        private readonly CategoriaRepositorio _categorias;

        public HomeController(ProdutoRepositorio produtos, CategoriaRepositorio categorias)
        {
            _produtos = produtos;
            _categorias = categorias;
        }

        public IActionResult Index(int? categoriaId)
        {
            return View(new HomeViewModel
            {
                CategoriaSelecionada = categoriaId,
                Categorias = _categorias.Listar(),
                Destaques = categoriaId is null
                    ? _produtos.Listar(somenteAtivos: true, somenteDestaques: true)
                    : new(),
                Cardapio = _produtos.Listar(categoriaId: categoriaId, somenteAtivos: true)
            });
        }

        public IActionResult Detalhes(int id)
        {
            var produto = _produtos.Obter(id);
            if (produto is null || !produto.Ativo) return NotFound();
            return View(produto);
        }

        [Route("Home/Status/{codigo:int}")]
        [IgnoreAntiforgeryToken]
        public IActionResult Status(int codigo) => View(codigo);

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [IgnoreAntiforgeryToken]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
