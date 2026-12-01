using MySqlConnector;
using Pizzaria.Models;

namespace Pizzaria.Data
{
    public class UsuarioRepositorio
    {
        private readonly Banco _banco;

        public UsuarioRepositorio(Banco banco) => _banco = banco;

        private const string Select =
            "SELECT id, nome, email, senha_hash, telefone, perfil, ativo, criado_em FROM usuario";

        public List<Usuario> Listar()
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(Select + " ORDER BY perfil DESC, nome");
            using var leitor = comando.ExecuteReader();

            var lista = new List<Usuario>();
            while (leitor.Read()) lista.Add(Mapear(leitor));
            return lista;
        }

        public Usuario? Obter(int id)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(Select + " WHERE id = @id", ("@id", id));
            using var leitor = comando.ExecuteReader();
            return leitor.Read() ? Mapear(leitor) : null;
        }

        public Usuario? ObterPorEmail(string email)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(Select + " WHERE email = @email", ("@email", email));
            using var leitor = comando.ExecuteReader();
            return leitor.Read() ? Mapear(leitor) : null;
        }

        /// <summary>Retorna false quando o e-mail já está cadastrado.</summary>
        public bool Inserir(Usuario usuario)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(@"
                INSERT INTO usuario (nome, email, senha_hash, telefone, perfil, ativo, criado_em)
                VALUES (@nome, @email, @senha, @telefone, @perfil, @ativo, @criado)",
                ("@nome", usuario.Nome), ("@email", usuario.Email), ("@senha", usuario.SenhaHash),
                ("@telefone", usuario.Telefone), ("@perfil", (int)usuario.Perfil),
                ("@ativo", usuario.Ativo), ("@criado", DateTime.UtcNow));
            try
            {
                comando.ExecuteNonQuery();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                return false;
            }
            usuario.Id = (int)comando.LastInsertedId;
            return true;
        }

        /// <summary>Retorna false quando o e-mail já pertence a outro usuário.</summary>
        public bool Atualizar(Usuario usuario)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(@"
                UPDATE usuario
                   SET nome = @nome, email = @email, senha_hash = @senha, telefone = @telefone,
                       perfil = @perfil, ativo = @ativo
                 WHERE id = @id",
                ("@nome", usuario.Nome), ("@email", usuario.Email), ("@senha", usuario.SenhaHash),
                ("@telefone", usuario.Telefone), ("@perfil", (int)usuario.Perfil),
                ("@ativo", usuario.Ativo), ("@id", usuario.Id));
            try
            {
                comando.ExecuteNonQuery();
                return true;
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                return false;
            }
        }

        public void Excluir(int id)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando("DELETE FROM usuario WHERE id = @id", ("@id", id));
            comando.ExecuteNonQuery();
        }

        public int ContarAdministradoresAtivos()
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(
                "SELECT COUNT(*) FROM usuario WHERE perfil = @perfil AND ativo = 1",
                ("@perfil", (int)PerfilUsuario.Administrador));
            return Convert.ToInt32(comando.ExecuteScalar());
        }

        private static Usuario Mapear(MySqlDataReader leitor) => new()
        {
            Id = leitor.GetInt32("id"),
            Nome = leitor.GetString("nome"),
            Email = leitor.GetString("email"),
            SenhaHash = leitor.GetString("senha_hash"),
            Telefone = leitor.TextoOuNulo("telefone"),
            Perfil = (PerfilUsuario)leitor.GetInt32("perfil"),
            Ativo = leitor.GetBoolean("ativo"),
            CriadoEm = leitor.GetDateTime("criado_em")
        };
    }
}
