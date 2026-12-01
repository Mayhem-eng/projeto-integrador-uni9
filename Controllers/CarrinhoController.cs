using Microsoft.AspNetCore.Mvc;
using Pizzaria.Data;
using Pizzaria.Infra;
using Pizzaria.Models;
using Pizzaria.Services;
using Pizzaria.ViewModels;

namespace Pizzaria.Controllers
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class CarrinhoController : Controller
    {
        private const string UltimoPedido = "UltimoPedidoId";

        private readonly CarrinhoService _carrinho;
        private readonly ProdutoRepositorio _produtos;
        private readonly PedidoRepositorio _pedidos;
        private readonly UsuarioRepositorio _usuarios;

        public CarrinhoController(CarrinhoService carrinho, ProdutoRepositorio produtos,
            PedidoRepositorio pedidos, UsuarioRepositorio usuarios)
        {
            _carrinho = carrinho;
            _produtos = produtos;
            _pedidos = pedidos;
            _usuarios = usuarios;
        }

        public IActionResult Index()
        {
            var carrinho = _carrinho.Obter();
            AvisarRemovidos(carrinho);
            return View(carrinho);
        }

        [HttpPost]
        public IActionResult Adicionar(int produtoId, int quantidade = 1)
        {
            var produto = _produtos.Obter(produtoId);
            if (produto is null || !produto.Ativo)
            {
                TempData["Erro"] = "Este produto não está mais disponível.";
                return RedirectToAction("Index", "Home");
            }

            _carrinho.Adicionar(produtoId, quantidade);
            TempData["Sucesso"] = $"{produto.Nome} adicionado ao carrinho.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Atualizar(int produtoId, int quantidade)
        {
            _carrinho.Atualizar(produtoId, quantidade);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Remover(int produtoId)
        {
            _carrinho.Remover(produtoId);
            TempData["Sucesso"] = "Item removido do carrinho.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Finalizar()
        {
            var carrinho = _carrinho.Obter();
            AvisarRemovidos(carrinho);
            if (carrinho.Vazio) return RedirectToAction(nameof(Index));

            var modelo = new CheckoutViewModel { Carrinho = carrinho, TotalExibido = carrinho.Total };

            var usuario = UsuarioLogado();
            if (usuario is not null)
            {
                modelo.NomeCliente = usuario.Nome;
                modelo.Telefone = usuario.Telefone ?? string.Empty;
            }
            return View(modelo);
        }

        [HttpPost]
        public IActionResult Finalizar(CheckoutViewModel modelo)
        {
            var carrinho = _carrinho.Obter();
            if (carrinho.TeveItensRemovidos || carrinho.Vazio)
            {
                AvisarRemovidos(carrinho);
                return RedirectToAction(nameof(Index));
            }
            modelo.Carrinho = carrinho;

            if (modelo.TotalExibido != carrinho.Total)
            {
                ModelState.AddModelError(string.Empty,
                    "O valor do carrinho mudou. Confira o novo total e confirme o pedido novamente.");
                modelo.TotalExibido = carrinho.Total;
                ModelState.Remove(nameof(modelo.TotalExibido));
            }

            bool emDinheiro = modelo.FormaPagamento == FormaPagamento.Dinheiro;
            if (emDinheiro && modelo.TrocoPara < carrinho.Total)
            {
                ModelState.AddModelError(nameof(modelo.TrocoPara),
                    "O troco deve ser para um valor igual ou maior que o total.");
            }
            if (!emDinheiro)
            {
                // O campo de troco só vale para pagamento em dinheiro.
                ModelState.Remove(nameof(modelo.TrocoPara));
                modelo.TrocoPara = null;
            }

            if (!ModelState.IsValid) return View(modelo);

            var pedido = new Pedido
            {
                UsuarioId = UsuarioLogado()?.Id,
                NomeCliente = modelo.NomeCliente.Trim(),
                Telefone = modelo.Telefone.Trim(),
                Endereco = modelo.Endereco.Trim(),
                Numero = modelo.Numero.Trim(),
                Complemento = modelo.Complemento?.Trim(),
                Bairro = modelo.Bairro.Trim(),
                FormaPagamento = modelo.FormaPagamento!.Value,
                TrocoPara = modelo.TrocoPara,
                Observacao = modelo.Observacao?.Trim(),
                Total = carrinho.Total,
                Itens = carrinho.Itens.Select(i => new ItemPedido
                {
                    ProdutoId = i.Produto.Id,
                    NomeProduto = i.Produto.Nome,
                    Tamanho = i.Produto.Tamanho,
                    PrecoUnitario = i.Produto.Preco!.Value,
                    Quantidade = i.Quantidade
                }).ToList()
            };

            var id = _pedidos.Inserir(pedido);
            _carrinho.Limpar();
            HttpContext.Session.SetInt32(UltimoPedido, id);
            return RedirectToAction(nameof(Confirmacao), new { id });
        }

        public IActionResult Confirmacao(int id)
        {
            var pedido = _pedidos.Obter(id);
            if (pedido is null) return NotFound();

            // Só quem fez o pedido pode ver os dados dele.
            var usuarioId = HttpContext.Session.ObterUsuarioId();
            bool dono = HttpContext.Session.GetInt32(UltimoPedido) == id
                        || (usuarioId is not null && pedido.UsuarioId == usuarioId);
            if (!dono) return NotFound();

            return View(pedido);
        }

        private Usuario? UsuarioLogado()
        {
            var id = HttpContext.Session.ObterUsuarioId();
            var usuario = id is null ? null : _usuarios.Obter(id.Value);
            return usuario is { Ativo: true } ? usuario : null;
        }

        private void AvisarRemovidos(Carrinho carrinho)
        {
            if (carrinho.TeveItensRemovidos)
                TempData["Erro"] = "Alguns itens saíram do cardápio e foram removidos do seu carrinho.";
        }
    }
}
