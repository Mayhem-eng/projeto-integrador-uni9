using System.ComponentModel.DataAnnotations;

namespace Pizzaria.Models
{
    public class Produto
    {
        public static readonly string[] Tamanhos =
        {
            "Broto", "Média", "Grande", "Família", "350 ml", "600 ml", "1,5 L", "2 L", "Único"
        };

        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome do produto.")]
        [StringLength(100, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Descrição / Ingredientes")]
        [Required(ErrorMessage = "Informe a descrição ou os ingredientes.")]
        [StringLength(500, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        [Display(Name = "Preço (R$)")]
        [Required(ErrorMessage = "Informe o preço.")]
        [Range(0.01, 9999.99, ErrorMessage = "O preço deve ficar entre 0,01 e 9.999,99.")]
        [DisplayFormat(DataFormatString = "{0:0.00}", ApplyFormatInEditMode = true)]
        public decimal? Preco { get; set; }

        [Required(ErrorMessage = "Selecione o tamanho.")]
        [StringLength(30)]
        public string Tamanho { get; set; } = string.Empty;

        [Display(Name = "Categoria")]
        [Required(ErrorMessage = "Selecione a categoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione a categoria.")]
        public int? CategoriaId { get; set; }

        [Display(Name = "Caminho da imagem")]
        [Required(ErrorMessage = "Informe o caminho da imagem.")]
        [StringLength(200, ErrorMessage = "Use no máximo {1} caracteres.")]
        [RegularExpression(@"^/images/[A-Za-z0-9_\-/]+\.(jpg|jpeg|png|webp)$",
            ErrorMessage = "Use o formato /images/pasta/arquivo.jpg (sem espaços ou acentos).")]
        public string CaminhoImagem { get; set; } = string.Empty;

        public bool Ativo { get; set; } = true;

        [Display(Name = "Destaque na página inicial")]
        public bool Destaque { get; set; }

        /// <summary>Preenchido pelo JOIN com a tabela de categorias.</summary>
        public string? CategoriaNome { get; set; }
    }
}
