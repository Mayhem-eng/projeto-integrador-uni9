using Microsoft.AspNetCore.Mvc;
using Pizzaria.Data;
using Pizzaria.Infra;
using Pizzaria.Models;

namespace Pizzaria.Areas.Admin.Controllers
{
    public class PedidosController : AdminController
    {
        private readonly PedidoRepositorio _pedidos;

        public PedidosController(PedidoRepositorio pedidos) => _pedidos = pedidos;

        public IActionResult Index(StatusPedido? status)
        {
            ViewData["Status"] = status;
            return View(_pedidos.Listar(status));
        }

        public IActionResult Detalhes(int id)
        {
            var pedido = _pedidos.Obter(id);
            return pedido is null ? NotFound() : View(pedido);
        }

        /// <summary>Avança o pedido para a próxima etapa do fluxo.</summary>
        [HttpPost]
        public IActionResult Avancar(int id, StatusPedido statusAtual)
        {
            var pedido = _pedidos.Obter(id);
            if (pedido is null) return NotFound();

            if (pedido.Status == statusAtual && pedido.ProximoStatus is { } proximo
                && _pedidos.AlterarStatus(id, statusAtual, proximo))
                TempData["Sucesso"] = $"Pedido #{id}: {proximo.Texto()}.";
            else
                TempData["Erro"] = "O status deste pedido já foi alterado. Confira a situação atual.";

            return RedirectToAction(nameof(Detalhes), new { id });
        }

        [HttpPost]
        public IActionResult Cancelar(int id)
        {
            var pedido = _pedidos.Obter(id);
            if (pedido is null) return NotFound();

            if (pedido.PodeCancelar && _pedidos.AlterarStatus(id, pedido.Status, StatusPedido.Cancelado))
                TempData["Sucesso"] = $"Pedido #{id} cancelado.";
            else
                TempData["Erro"] = "Este pedido não pode mais ser cancelado.";

            return RedirectToAction(nameof(Detalhes), new { id });
        }

        [HttpGet]
        public IActionResult Excluir(int id)
        {
            var pedido = _pedidos.Obter(id);
            return pedido is null ? NotFound() : View(pedido);
        }

        [HttpPost, ActionName("Excluir")]
        public IActionResult ConfirmarExclusao(int id)
        {
            _pedidos.Excluir(id);
            TempData["Sucesso"] = $"Pedido #{id} excluído.";
            return RedirectToAction(nameof(Index));
        }
    }
}
