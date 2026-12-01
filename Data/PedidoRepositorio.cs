using MySqlConnector;
using Pizzaria.Models;

namespace Pizzaria.Data
{
    public class ResumoPedidos
    {
        public Dictionary<StatusPedido, int> PorStatus { get; } = new();
        public decimal TotalEntregue { get; set; }
        public int Quantidade(StatusPedido status) => PorStatus.GetValueOrDefault(status);
    }

    public class PedidoRepositorio
    {
        private readonly Banco _banco;

        public PedidoRepositorio(Banco banco) => _banco = banco;

        private const string Select = @"
            SELECT id, usuario_id, nome_cliente, telefone, endereco, numero, complemento, bairro,
                   forma_pagamento, troco_para, observacao, total, status, criado_em, atualizado_em
              FROM pedido";

        /// <summary>Grava o pedido e os itens em uma única transação (ou grava tudo, ou nada).</summary>
        public int Inserir(Pedido pedido)
        {
            using var conexao = _banco.PegarConexao();
            using var transacao = conexao.BeginTransaction();
            var agora = DateTime.UtcNow;

            using var comando = conexao.Comando(@"
                INSERT INTO pedido (usuario_id, nome_cliente, telefone, endereco, numero, complemento, bairro,
                                    forma_pagamento, troco_para, observacao, total, status, criado_em, atualizado_em)
                VALUES (@usuario, @nome, @telefone, @endereco, @numero, @complemento, @bairro,
                        @forma, @troco, @observacao, @total, @status, @agora, @agora)",
                ("@usuario", pedido.UsuarioId), ("@nome", pedido.NomeCliente), ("@telefone", pedido.Telefone),
                ("@endereco", pedido.Endereco), ("@numero", pedido.Numero), ("@complemento", pedido.Complemento),
                ("@bairro", pedido.Bairro), ("@forma", (int)pedido.FormaPagamento), ("@troco", pedido.TrocoPara),
                ("@observacao", pedido.Observacao), ("@total", pedido.Total),
                ("@status", (int)StatusPedido.Recebido), ("@agora", agora));
            comando.Transaction = transacao;
            comando.ExecuteNonQuery();
            pedido.Id = (int)comando.LastInsertedId;

            foreach (var item in pedido.Itens)
            {
                using var comandoItem = conexao.Comando(@"
                    INSERT INTO item_pedido (pedido_id, produto_id, nome_produto, tamanho, preco_unitario, quantidade)
                    VALUES (@pedido, @produto, @nome, @tamanho, @preco, @quantidade)",
                    ("@pedido", pedido.Id), ("@produto", item.ProdutoId), ("@nome", item.NomeProduto),
                    ("@tamanho", item.Tamanho), ("@preco", item.PrecoUnitario), ("@quantidade", item.Quantidade));
                comandoItem.Transaction = transacao;
                comandoItem.ExecuteNonQuery();
            }

            transacao.Commit();
            return pedido.Id;
        }

        public List<Pedido> Listar(StatusPedido? status = null, int? usuarioId = null)
        {
            var filtros = new List<string>();
            var parametros = new List<(string, object?)>();
            if (status is not null)
            {
                filtros.Add("status = @status");
                parametros.Add(("@status", (int)status.Value));
            }
            if (usuarioId is not null)
            {
                filtros.Add("usuario_id = @usuario");
                parametros.Add(("@usuario", usuarioId));
            }

            var sql = Select
                + (filtros.Count > 0 ? " WHERE " + string.Join(" AND ", filtros) : "")
                + " ORDER BY id DESC";

            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(sql, parametros.ToArray());
            using var leitor = comando.ExecuteReader();

            var lista = new List<Pedido>();
            while (leitor.Read()) lista.Add(Mapear(leitor));
            return lista;
        }

        public Pedido? Obter(int id)
        {
            using var conexao = _banco.PegarConexao();

            Pedido? pedido;
            using (var comando = conexao.Comando(Select + " WHERE id = @id", ("@id", id)))
            using (var leitor = comando.ExecuteReader())
            {
                pedido = leitor.Read() ? Mapear(leitor) : null;
            }
            if (pedido is null) return null;

            using var comandoItens = conexao.Comando(@"
                SELECT id, pedido_id, produto_id, nome_produto, tamanho, preco_unitario, quantidade
                  FROM item_pedido WHERE pedido_id = @id ORDER BY id", ("@id", id));
            using var leitorItens = comandoItens.ExecuteReader();
            while (leitorItens.Read())
            {
                pedido.Itens.Add(new ItemPedido
                {
                    Id = leitorItens.GetInt32("id"),
                    PedidoId = leitorItens.GetInt32("pedido_id"),
                    ProdutoId = leitorItens.InteiroOuNulo("produto_id"),
                    NomeProduto = leitorItens.GetString("nome_produto"),
                    Tamanho = leitorItens.GetString("tamanho"),
                    PrecoUnitario = leitorItens.GetDecimal("preco_unitario"),
                    Quantidade = leitorItens.GetInt32("quantidade")
                });
            }
            return pedido;
        }

        /// <summary>
        /// Só altera se o pedido ainda estiver no status esperado, evitando que dois cliques
        /// (ou dois administradores) pulem etapas.
        /// </summary>
        public bool AlterarStatus(int id, StatusPedido atual, StatusPedido novo)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(@"
                UPDATE pedido SET status = @novo, atualizado_em = @agora
                 WHERE id = @id AND status = @atual",
                ("@novo", (int)novo), ("@agora", DateTime.UtcNow), ("@id", id), ("@atual", (int)atual));
            return comando.ExecuteNonQuery() > 0;
        }

        /// <summary>Os itens são removidos junto (ON DELETE CASCADE).</summary>
        public void Excluir(int id)
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando("DELETE FROM pedido WHERE id = @id", ("@id", id));
            comando.ExecuteNonQuery();
        }

        public ResumoPedidos Resumo()
        {
            using var conexao = _banco.PegarConexao();
            using var comando = conexao.Comando(
                "SELECT status, COUNT(*) AS quantidade, SUM(total) AS soma FROM pedido GROUP BY status");
            using var leitor = comando.ExecuteReader();

            var resumo = new ResumoPedidos();
            while (leitor.Read())
            {
                var status = (StatusPedido)leitor.GetInt32("status");
                resumo.PorStatus[status] = leitor.GetInt32("quantidade");
                if (status == StatusPedido.Entregue) resumo.TotalEntregue = leitor.GetDecimal("soma");
            }
            return resumo;
        }

        private static Pedido Mapear(MySqlDataReader leitor) => new()
        {
            Id = leitor.GetInt32("id"),
            UsuarioId = leitor.InteiroOuNulo("usuario_id"),
            NomeCliente = leitor.GetString("nome_cliente"),
            Telefone = leitor.GetString("telefone"),
            Endereco = leitor.GetString("endereco"),
            Numero = leitor.GetString("numero"),
            Complemento = leitor.TextoOuNulo("complemento"),
            Bairro = leitor.GetString("bairro"),
            FormaPagamento = (FormaPagamento)leitor.GetInt32("forma_pagamento"),
            TrocoPara = leitor.DecimalOuNulo("troco_para"),
            Observacao = leitor.TextoOuNulo("observacao"),
            Total = leitor.GetDecimal("total"),
            Status = (StatusPedido)leitor.GetInt32("status"),
            CriadoEm = leitor.GetDateTime("criado_em"),
            AtualizadoEm = leitor.GetDateTime("atualizado_em")
        };
    }
}
