using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pizzaria.Data;
using Pizzaria.Infra;
using Pizzaria.Models;
using Pizzaria.ViewModels;

namespace Pizzaria.Controllers
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class ContaController : Controller
    {
        private readonly UsuarioRepositorio _usuarios;
        private readonly PedidoRepositorio _pedidos;
        private readonly IPasswordHasher<Usuario> _hasher;

        public ContaController(UsuarioRepositorio usuarios, PedidoRepositorio pedidos,
            IPasswordHasher<Usuario> hasher)
        {
            _usuarios = usuarios;
            _pedidos = pedidos;
            _hasher = hasher;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel modelo, string? returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(modelo);

            var usuario = _usuarios.ObterPorEmail(modelo.Email.Trim());
            var senhaOk = usuario is { Ativo: true } &&
                _hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, modelo.Senha)
                    != PasswordVerificationResult.Failed;

            if (!senhaOk)
            {
                ModelState.AddModelError(string.Empty, "E-mail ou senha inválidos.");
                return View(modelo);
            }

            HttpContext.Session.Entrar(usuario!);
            TempData["Sucesso"] = $"Olá, {usuario!.Nome}!";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return usuario.Perfil == PerfilUsuario.Administrador
                ? RedirectToAction("Index", "Painel", new { area = "Admin" })
                : RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Cadastro() => View(new CadastroViewModel());

        [HttpPost]
        public IActionResult Cadastro(CadastroViewModel modelo)
        {
            if (!ModelState.IsValid) return View(modelo);

            // O cadastro público sempre cria um Cliente.
            var usuario = new Usuario
            {
                Nome = modelo.Nome.Trim(),
                Email = modelo.Email.Trim().ToLowerInvariant(),
                Telefone = modelo.Telefone?.Trim(),
                Perfil = PerfilUsuario.Cliente
            };
            usuario.SenhaHash = _hasher.HashPassword(usuario, modelo.Senha);

            if (!_usuarios.Inserir(usuario))
            {
                ModelState.AddModelError(nameof(modelo.Email), "Este e-mail já está cadastrado.");
                return View(modelo);
            }

            HttpContext.Session.Entrar(usuario);
            TempData["Sucesso"] = "Cadastro realizado com sucesso!";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult Sair()
        {
            HttpContext.Session.Sair();
            TempData["Sucesso"] = "Você saiu da sua conta.";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult MeusPedidos()
        {
            var id = HttpContext.Session.ObterUsuarioId();
            if (id is null || _usuarios.Obter(id.Value) is not { Ativo: true })
            {
                HttpContext.Session.Sair();
                return RedirectToAction(nameof(Login), new { returnUrl = Url.Action(nameof(MeusPedidos)) });
            }
            return View(_pedidos.Listar(usuarioId: id));
        }
    }
}
