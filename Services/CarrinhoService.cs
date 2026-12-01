using Pizzaria.Data;
using Pizzaria.Infra;
using Pizzaria.Models;

namespace Pizzaria.Services
{
    /// <summary>O que fica guardado na Session: apenas produto e quantidade.</summary>
    public class ItemSessao
    {
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }

    public record ItemCarrinho(Produto Produto, int Quantidade)
    {
        public decimal Subtotal => (Produto.Preco ?? 0) * Quantidade;
    }

    public class Carrinho
    {
        public List<ItemCarrinho> Itens { get; init; } = new();
        public decimal Total => Itens.Sum(i => i.Subtotal);
        public bool Vazio => Itens.Count == 0;

        /// <summary>True quando algum produto saiu do cardápio e foi retirado do carrinho.</summary>
        public bool TeveItensRemovidos { get; init; }
    }

    /// <summary>Carrinho de compras armazenado na Session.</summary>
    public class CarrinhoService
    {
        public const string Chave = "Carrinho";
        public const int QuantidadeMaxima = 50;

        private readonly IHttpContextAccessor _acessor;
        private readonly ProdutoRepositorio _produtos;

        public CarrinhoService(IHttpContextAccessor acessor, ProdutoRepositorio produtos)
        {
            _acessor = acessor;
            _produtos = produtos;
        }

        private ISession Sessao => _acessor.HttpContext!.Session;

        private List<ItemSessao> Ler() => Sessao.GetObjeto<List<ItemSessao>>(Chave) ?? new();

        private void Gravar(List<ItemSessao> itens) => Sessao.SetObjeto(Chave, itens);

        /// <summary>Monta o carrinho com nome e preço atuais do banco.</summary>
        public Carrinho Obter()
        {
            var itens = Ler();
            if (itens.Count == 0) return new Carrinho();

            var ativos = _produtos.Listar(somenteAtivos: true).ToDictionary(p => p.Id);
            var validos = itens.Where(i => ativos.ContainsKey(i.ProdutoId)).ToList();
            bool removeu = validos.Count != itens.Count;
            if (removeu) Gravar(validos);

            return new Carrinho
            {
                Itens = validos.Select(i => new ItemCarrinho(ativos[i.ProdutoId], i.Quantidade)).ToList(),
                TeveItensRemovidos = removeu
            };
        }

        public void Adicionar(int produtoId, int quantidade)
        {
            var itens = Ler();
            var item = itens.FirstOrDefault(i => i.ProdutoId == produtoId);
            quantidade = Math.Clamp(quantidade, 1, QuantidadeMaxima);

            if (item is null) itens.Add(new ItemSessao { ProdutoId = produtoId, Quantidade = quantidade });
            else item.Quantidade = Math.Min(item.Quantidade + quantidade, QuantidadeMaxima);

            Gravar(itens);
        }

        /// <summary>Quantidade zero ou negativa remove o item.</summary>
        public void Atualizar(int produtoId, int quantidade)
        {
            var itens = Ler();
            var item = itens.FirstOrDefault(i => i.ProdutoId == produtoId);
            if (item is null) return;

            if (quantidade <= 0) itens.Remove(item);
            else item.Quantidade = Math.Min(quantidade, QuantidadeMaxima);

            Gravar(itens);
        }

        public void Remover(int produtoId) => Atualizar(produtoId, 0);

        public void Limpar() => Sessao.Remove(Chave);

        public int QuantidadeTotal() => Ler().Sum(i => i.Quantidade);
    }
}
