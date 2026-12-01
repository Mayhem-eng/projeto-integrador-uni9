using Pizzaria.Models;

namespace Pizzaria.ViewModels
{
    public class HomeViewModel
    {
        public List<Produto> Destaques { get; init; } = new();
        public List<Categoria> Categorias { get; init; } = new();
        public List<Produto> Cardapio { get; init; } = new();
        public int? CategoriaSelecionada { get; init; }
    }
}
