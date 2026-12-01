using MySqlConnector;
using Pizzaria.Models;

namespace Pizzaria.Data
{
    public class CategoriaRepositorio
    {
        private readonly Banco _banco;

        public CategoriaRepositorio(Banco banco) => _banco = banco;

        private const string Select = @"
            SELECT c.id, c.nome, c.descricao,
                   (SELECT COUNT(*) FROM produto p WHERE p.categoria_id = c.id) AS total_produtos
              FROM categoria c";

        public List<Categoria> Listar()
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(Select + " ORDER BY c.id");
            using var leitor = comando.ExecuteReader();

            var lista = new List<Categoria>();
            while (leitor.Read()) lista.Add(Mapear(leitor));
            return lista;
        }

        public Categoria? Obter(int id)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(Select + " WHERE c.id = @id", ("@id", id));
            using var leitor = comando.ExecuteReader();
            return leitor.Read() ? Mapear(leitor) : null;
        }

        public bool NomeEmUso(string nome, int ignorarId = 0)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(
                "SELECT COUNT(*) FROM categoria WHERE nome = @nome AND id <> @id",
                ("@nome", nome), ("@id", ignorarId));
            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }

        public void Inserir(Categoria categoria)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(
                "INSERT INTO categoria (nome, descricao) VALUES (@nome, @descricao)",
                ("@nome", categoria.Nome), ("@descricao", categoria.Descricao));
            comando.ExecuteNonQuery();
            categoria.Id = (int)comando.LastInsertedId;
        }

        public void Atualizar(Categoria categoria)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(
                "UPDATE categoria SET nome = @nome, descricao = @descricao WHERE id = @id",
                ("@nome", categoria.Nome), ("@descricao", categoria.Descricao), ("@id", categoria.Id));
            comando.ExecuteNonQuery();
        }

        /// <summary>Exclui somente se não houver produtos vinculados.</summary>
        public bool Excluir(int id)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(@"
                DELETE FROM categoria
                 WHERE id = @id
                   AND NOT EXISTS (SELECT 1 FROM produto WHERE categoria_id = @id)", ("@id", id));
            return comando.ExecuteNonQuery() > 0;
        }

        private static Categoria Mapear(MySqlDataReader leitor) => new()
        {
            Id = leitor.GetInt32("id"),
            Nome = leitor.GetString("nome"),
            Descricao = leitor.TextoOuNulo("descricao"),
            TotalProdutos = leitor.GetInt32("total_produtos")
        };
    }
}
