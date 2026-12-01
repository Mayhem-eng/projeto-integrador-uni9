using MySqlConnector;
using Pizzaria.Models;

namespace Pizzaria.Data
{
    public class ProdutoRepositorio
    {
        private readonly Banco _banco;

        public ProdutoRepositorio(Banco banco) => _banco = banco;

        private const string Select = @"
            SELECT p.id, p.nome, p.descricao, p.preco, p.tamanho, p.categoria_id,
                   p.caminho_imagem, p.ativo, p.destaque, c.nome AS categoria_nome
              FROM produto p
              INNER JOIN categoria c ON c.id = p.categoria_id";

        /// <summary>Consulta com filtros opcionais.</summary>
        public List<Produto> Listar(int? categoriaId = null, string? busca = null,
            bool somenteAtivos = false, bool somenteDestaques = false)
        {
            var filtros = new List<string>();
            var parametros = new List<(string, object?)>();

            if (categoriaId is not null)
            {
                filtros.Add("p.categoria_id = @categoria");
                parametros.Add(("@categoria", categoriaId));
            }
            if (!string.IsNullOrWhiteSpace(busca))
            {
                filtros.Add("p.nome LIKE @busca");
                var termo = busca.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
                parametros.Add(("@busca", $"%{termo}%"));
            }
            if (somenteAtivos) filtros.Add("p.ativo = 1");
            if (somenteDestaques) filtros.Add("p.destaque = 1");

            var sql = Select
                + (filtros.Count > 0 ? " WHERE " + string.Join(" AND ", filtros) : "")
                + " ORDER BY c.id, p.nome";

            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(sql, parametros.ToArray());
            using var leitor = comando.ExecuteReader();

            var lista = new List<Produto>();
            while (leitor.Read()) lista.Add(Mapear(leitor));
            return lista;
        }

        public Produto? Obter(int id)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(Select + " WHERE p.id = @id", ("@id", id));
            using var leitor = comando.ExecuteReader();
            return leitor.Read() ? Mapear(leitor) : null;
        }

        public void Inserir(Produto produto)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(@"
                INSERT INTO produto (nome, descricao, preco, tamanho, categoria_id, caminho_imagem, ativo, destaque)
                VALUES (@nome, @descricao, @preco, @tamanho, @categoria, @imagem, @ativo, @destaque)",
                Parametros(produto));
            comando.ExecuteNonQuery();
            produto.Id = (int)comando.LastInsertedId;
        }

        public void Atualizar(Produto produto)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(@"
                UPDATE produto
                   SET nome = @nome, descricao = @descricao, preco = @preco, tamanho = @tamanho,
                       categoria_id = @categoria, caminho_imagem = @imagem, ativo = @ativo, destaque = @destaque
                 WHERE id = @id",
                Parametros(produto));
            comando.ExecuteNonQuery();
        }

        public void Excluir(int id)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando("DELETE FROM produto WHERE id = @id", ("@id", id));
            comando.ExecuteNonQuery();
        }

        private static (string, object?)[] Parametros(Produto p) => new (string, object?)[]
        {
            ("@id", p.Id),
            ("@nome", p.Nome),
            ("@descricao", p.Descricao),
            ("@preco", p.Preco),
            ("@tamanho", p.Tamanho),
            ("@categoria", p.CategoriaId),
            ("@imagem", p.CaminhoImagem),
            ("@ativo", p.Ativo),
            ("@destaque", p.Destaque)
        };

        private static Produto Mapear(MySqlDataReader leitor) => new()
        {
            Id = leitor.GetInt32("id"),
            Nome = leitor.GetString("nome"),
            Descricao = leitor.GetString("descricao"),
            Preco = leitor.GetDecimal("preco"),
            Tamanho = leitor.GetString("tamanho"),
            CategoriaId = leitor.GetInt32("categoria_id"),
            CaminhoImagem = leitor.GetString("caminho_imagem"),
            Ativo = leitor.GetBoolean("ativo"),
            Destaque = leitor.GetBoolean("destaque"),
            CategoriaNome = leitor.GetString("categoria_nome")
        };
    }
}
