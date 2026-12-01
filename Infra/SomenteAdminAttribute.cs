using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Pizzaria.Data;
using Pizzaria.Models;

namespace Pizzaria.Infra
{
    /// <summary>
    /// Protege o painel: sem login redireciona para a tela de Login.
    /// O usuário é conferido no banco a cada requisição, então quem for excluído,
    /// desativado ou rebaixado perde o acesso na hora.
    /// </summary>
    public class SomenteAdminAttribute : TypeFilterAttribute
    {
        public SomenteAdminAttribute() : base(typeof(Filtro)) { }

        private class Filtro : IAuthorizationFilter
        {
            private readonly UsuarioRepositorio _usuarios;
            private readonly ITempDataDictionaryFactory _tempData;

            public Filtro(UsuarioRepositorio usuarios, ITempDataDictionaryFactory tempData)
            {
                _usuarios = usuarios;
                _tempData = tempData;
            }

            public void OnAuthorization(AuthorizationFilterContext contexto)
            {
                var sessao = contexto.HttpContext.Session;
                var id = sessao.ObterUsuarioId();
                var usuario = id is null ? null : _usuarios.Obter(id.Value);

                if (usuario is { Ativo: true, Perfil: PerfilUsuario.Administrador })
                {
                    sessao.Entrar(usuario);
                    return;
                }

                if (usuario is { Ativo: true }) sessao.Entrar(usuario);
                else if (id is not null) sessao.Sair();

                var tempData = _tempData.GetTempData(contexto.HttpContext);
                tempData["Erro"] = usuario is { Ativo: true }
                    ? "Seu usuário não tem acesso ao painel administrativo."
                    : "Faça login para acessar o painel administrativo.";
                tempData.Save();

                var requisicao = contexto.HttpContext.Request;
                var retorno = HttpMethods.IsGet(requisicao.Method)
                    ? $"{requisicao.PathBase}{requisicao.Path}{requisicao.QueryString}"
                    : null;

                contexto.Result = new RedirectToActionResult("Login", "Conta",
                    new { area = "", returnUrl = retorno });
            }
        }
    }
}
