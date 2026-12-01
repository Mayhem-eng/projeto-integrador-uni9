using Microsoft.AspNetCore.Mvc;
using Pizzaria.Data;
using Pizzaria.Models;

namespace Pizzaria.Areas.Admin.Controllers
{
    public class CategoriasController : AdminController
    {
        private readonly CategoriaRepositorio _categorias;

        public CategoriasController(CategoriaRepositorio categorias) => _categorias = categorias;

        public IActionResult Index() => View(_categorias.Listar());

        [HttpGet]
        public IActionResult Criar() => View("Formulario", new Categoria());

        [HttpPost]
        public IActionResult Criar([Bind("Nome,Descricao")] Categoria categoria)
        {
            if (!Validar(categoria)) return View("Formulario", categoria);

            _categorias.Inserir(categoria);
            TempData["Sucesso"] = "Categoria cadastrada.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var categoria = _categorias.Obter(id);
            return categoria is null ? NotFound() : View("Formulario", categoria);
        }

        [HttpPost]
        public IActionResult Editar([FromRoute] int id, [Bind("Nome,Descricao")] Categoria categoria)
        {
            if (_categorias.Obter(id) is null) return NotFound();
            categoria.Id = id;
            if (!Validar(categoria)) return View("Formulario", categoria);

            _categorias.Atualizar(categoria);
            TempData["Sucesso"] = "Categoria atualizada.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Excluir(int id)
        {
            var categoria = _categorias.Obter(id);
            return categoria is null ? NotFound() : View(categoria);
        }

        [HttpPost, ActionName("Excluir")]
        public IActionResult ConfirmarExclusao(int id)
        {
            if (_categorias.Excluir(id))
                TempData["Sucesso"] = "Categoria excluída.";
            else
                TempData["Erro"] = "Não foi possível excluir: existem produtos nesta categoria ou ela já foi removida.";
            return RedirectToAction(nameof(Index));
        }

        private bool Validar(Categoria categoria)
        {
            if (ModelState.IsValid && _categorias.NomeEmUso(categoria.Nome, categoria.Id))
                ModelState.AddModelError(nameof(categoria.Nome), "Já existe uma categoria com este nome.");
            return ModelState.IsValid;
        }
    }
}
