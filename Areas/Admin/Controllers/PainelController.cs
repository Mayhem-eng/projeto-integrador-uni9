using Microsoft.AspNetCore.Mvc;
using Pizzaria.Data;

namespace Pizzaria.Areas.Admin.Controllers
{
    public class PainelController : AdminController
    {
        private readonly PedidoRepositorio _pedidos;

        public PainelController(PedidoRepositorio pedidos) => _pedidos = pedidos;

        public IActionResult Index() => View(_pedidos.Resumo());
    }
}
