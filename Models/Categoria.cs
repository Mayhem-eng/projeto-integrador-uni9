using System.ComponentModel.DataAnnotations;

namespace Pizzaria.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome da categoria.")]
        [StringLength(60, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Descrição")]
        [StringLength(200, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string? Descricao { get; set; }

        /// <summary>Preenchido apenas nas listagens (não é coluna da tabela).</summary>
        public int TotalProdutos { get; set; }
    }
}
