namespace Pizzaria.Models
{
    public enum StatusPedido
    {
        Recebido = 0,
        EmPreparo = 1,
        SaiuParaEntrega = 2,
        Entregue = 3,
        Cancelado = 4
    }

    public enum FormaPagamento
    {
        Pix = 0,
        Dinheiro = 1,
        CartaoCredito = 2,
        CartaoDebito = 3
    }

    public class Pedido
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }
        public string NomeCliente { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string? Complemento { get; set; }
        public string Bairro { get; set; } = string.Empty;
        public FormaPagamento FormaPagamento { get; set; }
        public decimal? TrocoPara { get; set; }
        public string? Observacao { get; set; }
        public decimal Total { get; set; }
        public StatusPedido Status { get; set; } = StatusPedido.Recebido;
        public DateTime CriadoEm { get; set; }
        public DateTime AtualizadoEm { get; set; }
        public List<ItemPedido> Itens { get; set; } = new();

        /// <summary>Próxima etapa do fluxo, ou null quando o pedido já está encerrado.</summary>
        public StatusPedido? ProximoStatus => Status switch
        {
            StatusPedido.Recebido => StatusPedido.EmPreparo,
            StatusPedido.EmPreparo => StatusPedido.SaiuParaEntrega,
            StatusPedido.SaiuParaEntrega => StatusPedido.Entregue,
            _ => null
        };

        public bool PodeCancelar => ProximoStatus is not null;
    }

    public class ItemPedido
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }

        /// <summary>Fica null se o produto for excluído; nome e preço continuam guardados no item.</summary>
        public int? ProdutoId { get; set; }

        public string NomeProduto { get; set; } = string.Empty;
        public string Tamanho { get; set; } = string.Empty;
        public decimal PrecoUnitario { get; set; }
        public int Quantidade { get; set; }
        public decimal Subtotal => PrecoUnitario * Quantidade;
    }
}
