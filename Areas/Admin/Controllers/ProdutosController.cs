using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pizzaria.Data;
using Pizzaria.Models;

namespace Pizzaria.Areas.Admin.Controllers
{
    public class ProdutosController : AdminController
    {
        private const string Campos =
            "Nome,Descricao,Preco,Tamanho,CategoriaId,CaminhoImagem,Ativo,Destaque";

        private readonly ProdutoRepositorio _produtos;
        private readonly CategoriaRepositorio _categorias;

        public ProdutosController(ProdutoRepositorio produtos, CategoriaRepositorio categorias)
        {
            _produtos = produtos;
            _categorias = categorias;
        }

        public IActionResult Index(int? categoriaId, string? busca)
        {
            ViewData["Busca"] = busca;
            ViewData["Categorias"] = new SelectList(_categorias.Listar(), "Id", "Nome", categoriaId);
            return View(_produtos.Listar(categoriaId, busca));
        }

        public IActionResult Detalhes(int id)
        {
            var produto = _produtos.Obter(id);
            return produto is null ? NotFound() : View(produto);
        }

        [HttpGet]
        public IActionResult Criar() => Formulario(new Produto());

        [HttpPost]
        public IActionResult Criar([Bind(Campos)] Produto produto)
        {
            if (!Validar(produto)) return Formulario(produto);

            _produtos.Inserir(produto);
            TempData["Sucesso"] = "Produto cadastrado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var produto = _produtos.Obter(id);
            return produto is null ? NotFound() : Formulario(produto);
        }

        [HttpPost]
        public IActionResult Editar([FromRoute] int id, [Bind(Campos)] Produto produto)
        {
            if (_produtos.Obter(id) is null) return NotFound();
            produto.Id = id;
            if (!Validar(produto)) return Formulario(produto);

            _produtos.Atualizar(produto);
            TempData["Sucesso"] = "Produto atualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Excluir(int id)
        {
            var produto = _produtos.Obter(id);
            return produto is null ? NotFound() : View(produto);
        }

        [HttpPost, ActionName("Excluir")]
        public IActionResult ConfirmarExclusao(int id)
        {
            _produtos.Excluir(id);
            TempData["Sucesso"] = "Produto excluído.";
            return RedirectToAction(nameof(Index));
        }

        private bool Validar(Produto produto)
        {
            if (produto.CategoriaId > 0 && _categorias.Obter(produto.CategoriaId.Value) is null)
                ModelState.AddModelError(nameof(produto.CategoriaId), "Categoria não encontrada.");
            if (!string.IsNullOrEmpty(produto.Tamanho) && !Produto.Tamanhos.Contains(produto.Tamanho))
                ModelState.AddModelError(nameof(produto.Tamanho), "Tamanho inválido.");
            return ModelState.IsValid;
        }

        private ViewResult Formulario(Produto produto)
        {
            ViewData["Categorias"] = new SelectList(_categorias.Listar(), "Id", "Nome");
            return View("Formulario", produto);
        }
    }
}
