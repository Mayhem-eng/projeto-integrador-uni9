using Microsoft.AspNetCore.Mvc;
using Pizzaria.Infra;

namespace Pizzaria.Areas.Admin.Controllers
{
    /// <summary>Base de todos os controllers do painel: área protegida.</summary>
    [Area("Admin")]
    [SomenteAdmin]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public abstract class AdminController : Controller
    {
    }
}
