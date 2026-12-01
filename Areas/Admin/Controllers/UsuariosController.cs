using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pizzaria.Data;
using Pizzaria.Infra;
using Pizzaria.Models;
using Pizzaria.ViewModels;

namespace Pizzaria.Areas.Admin.Controllers
{
    public class UsuariosController : AdminController
    {
        private readonly UsuarioRepositorio _usuarios;
        private readonly IPasswordHasher<Usuario> _hasher;

        public UsuariosController(UsuarioRepositorio usuarios, IPasswordHasher<Usuario> hasher)
        {
            _usuarios = usuarios;
            _hasher = hasher;
        }

        public IActionResult Index() => View(_usuarios.Listar());

        public IActionResult Detalhes(int id)
        {
            var usuario = _usuarios.Obter(id);
            return usuario is null ? NotFound() : View(usuario);
        }

        [HttpGet]
        public IActionResult Criar() => View("Formulario", new UsuarioFormViewModel());

        [HttpPost]
        public IActionResult Criar(UsuarioFormViewModel modelo)
        {
            modelo.Id = 0;
            if (string.IsNullOrWhiteSpace(modelo.Senha))
                ModelState.AddModelError(nameof(modelo.Senha), "Informe a senha.");
            ValidarPerfil(modelo);
            if (!ModelState.IsValid) return View("Formulario", modelo);

            var usuario = new Usuario();
            Copiar(modelo, usuario);
            if (!_usuarios.Inserir(usuario)) return EmailDuplicado(modelo);

            TempData["Sucesso"] = "Usuário cadastrado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var u = _usuarios.Obter(id);
            if (u is null) return NotFound();

            return View("Formulario", new UsuarioFormViewModel
            {
                Id = u.Id, Nome = u.Nome, Email = u.Email, Telefone = u.Telefone,
                Perfil = u.Perfil, Ativo = u.Ativo
            });
        }

        [HttpPost]
        public IActionResult Editar([FromRoute] int id, UsuarioFormViewModel modelo)
        {
            var usuario = _usuarios.Obter(id);
            if (usuario is null) return NotFound();
            modelo.Id = id;
            ValidarPerfil(modelo);

            bool perdeAcesso = !modelo.Ativo || modelo.Perfil != PerfilUsuario.Administrador;
            if (perdeAcesso && id == HttpContext.Session.ObterUsuarioId())
                ModelState.AddModelError(string.Empty,
                    "Você não pode desativar nem remover o perfil de administrador do seu próprio usuário.");
            else if (perdeAcesso && EhUnicoAdministrador(usuario))
                ModelState.AddModelError(string.Empty, "O sistema precisa de ao menos um administrador ativo.");

            if (!ModelState.IsValid) return View("Formulario", modelo);

            Copiar(modelo, usuario);
            if (!_usuarios.Atualizar(usuario)) return EmailDuplicado(modelo);

            if (id == HttpContext.Session.ObterUsuarioId()) HttpContext.Session.Entrar(usuario);
            TempData["Sucesso"] = "Usuário atualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Excluir(int id)
        {
            var usuario = _usuarios.Obter(id);
            return usuario is null ? NotFound() : View(usuario);
        }

        [HttpPost, ActionName("Excluir")]
        public IActionResult ConfirmarExclusao(int id)
        {
            var usuario = _usuarios.Obter(id);
            if (usuario is null) return NotFound();

            if (id == HttpContext.Session.ObterUsuarioId())
                TempData["Erro"] = "Você não pode excluir o seu próprio usuário.";
            else if (EhUnicoAdministrador(usuario))
                TempData["Erro"] = "O sistema precisa de ao menos um administrador ativo.";
            else
            {
                _usuarios.Excluir(id);
                TempData["Sucesso"] = "Usuário excluído.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool EhUnicoAdministrador(Usuario usuario) =>
            usuario is { Ativo: true, Perfil: PerfilUsuario.Administrador }
            && _usuarios.ContarAdministradoresAtivos() <= 1;

        private void ValidarPerfil(UsuarioFormViewModel modelo)
        {
            if (!Enum.IsDefined(modelo.Perfil))
                ModelState.AddModelError(nameof(modelo.Perfil), "Perfil inválido.");
        }

        private void Copiar(UsuarioFormViewModel origem, Usuario destino)
        {
            destino.Nome = origem.Nome.Trim();
            destino.Email = origem.Email.Trim().ToLowerInvariant();
            destino.Telefone = origem.Telefone?.Trim();
            destino.Perfil = origem.Perfil;
            destino.Ativo = origem.Ativo;
            // Na edição, senha em branco mantém a atual.
            if (!string.IsNullOrWhiteSpace(origem.Senha))
                destino.SenhaHash = _hasher.HashPassword(destino, origem.Senha);
        }

        private ViewResult EmailDuplicado(UsuarioFormViewModel modelo)
        {
            ModelState.AddModelError(nameof(modelo.Email), "Este e-mail já está cadastrado.");
            return View("Formulario", modelo);
        }
    }
}
