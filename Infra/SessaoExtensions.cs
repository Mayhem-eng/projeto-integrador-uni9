using System.Text.Json;
using Pizzaria.Models;

namespace Pizzaria.Infra
{
    public static class SessaoExtensions
    {
        private const string UsuarioId = "UsuarioId";
        private const string UsuarioNome = "UsuarioNome";
        private const string UsuarioAdmin = "UsuarioAdmin";

        public static void Entrar(this ISession sessao, Usuario usuario)
        {
            sessao.SetInt32(UsuarioId, usuario.Id);
            sessao.SetString(UsuarioNome, usuario.Nome);
            sessao.SetInt32(UsuarioAdmin, usuario.Perfil == PerfilUsuario.Administrador ? 1 : 0);
        }

        public static void Sair(this ISession sessao) => sessao.Clear();

        public static int? ObterUsuarioId(this ISession sessao) => sessao.GetInt32(UsuarioId);
        public static string? ObterUsuarioNome(this ISession sessao) => sessao.GetString(UsuarioNome);
        public static bool EhAdministrador(this ISession sessao) => sessao.GetInt32(UsuarioAdmin) == 1;

        public static void SetObjeto<T>(this ISession sessao, string chave, T valor) =>
            sessao.SetString(chave, JsonSerializer.Serialize(valor));

        public static T? GetObjeto<T>(this ISession sessao, string chave)
        {
            var json = sessao.GetString(chave);
            return json is null ? default : JsonSerializer.Deserialize<T>(json);
        }
    }
}
