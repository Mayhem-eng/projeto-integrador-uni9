using MySqlConnector;

namespace Pizzaria.Data
{
    /// <summary>
    /// Ponto único de conexão com o banco. Mantém o padrão do projeto base:
    /// abrir a conexão, montar o comando SQL e passar os valores por parâmetros.
    /// </summary>
    public class Banco
    {
        private readonly string _connectionString;

        public Banco(IConfiguration configuracao)
        {
            _connectionString = configuracao.GetConnectionString("PizzariaDb")
                ?? throw new InvalidOperationException("ConnectionString 'PizzariaDb' não configurada.");
        }

        public MySqlConnection PegarConexao()
        {
            var conexao = new MySqlConnection(_connectionString);
            conexao.Open();
            return conexao;
        }
    }

    public static class ComandoExtensions
    {
        public static MySqlCommand Comando(this MySqlConnection conexao, string sql,
            params (string Nome, object? Valor)[] parametros)
        {
            var comando = new MySqlCommand(sql, conexao);
            foreach (var (nome, valor) in parametros)
                comando.Parameters.AddWithValue(nome, valor ?? DBNull.Value);
            return comando;
        }

        public static string? TextoOuNulo(this MySqlDataReader leitor, string coluna)
        {
            int i = leitor.GetOrdinal(coluna);
            return leitor.IsDBNull(i) ? null : leitor.GetString(i);
        }

        public static int? InteiroOuNulo(this MySqlDataReader leitor, string coluna)
        {
            int i = leitor.GetOrdinal(coluna);
            return leitor.IsDBNull(i) ? null : leitor.GetInt32(i);
        }

        public static decimal? DecimalOuNulo(this MySqlDataReader leitor, string coluna)
        {
            int i = leitor.GetOrdinal(coluna);
            return leitor.IsDBNull(i) ? null : leitor.GetDecimal(i);
        }
    }
}
