using System.ComponentModel.DataAnnotations;
using Pizzaria.Models;
using Pizzaria.Services;

namespace Pizzaria.ViewModels
{
    public class CheckoutViewModel
    {
        [Display(Name = "Seu nome")]
        [Required(ErrorMessage = "Informe o seu nome.")]
        [StringLength(100, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string NomeCliente { get; set; } = string.Empty;

        [Display(Name = "Telefone / WhatsApp")]
        [Required(ErrorMessage = "Informe um telefone para contato.")]
        [RegularExpression(@"^[0-9()+\-\s]{8,20}$", ErrorMessage = "Telefone inválido.")]
        public string Telefone { get; set; } = string.Empty;

        [Display(Name = "Endereço (rua/avenida)")]
        [Required(ErrorMessage = "Informe o endereço.")]
        [StringLength(150, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string Endereco { get; set; } = string.Empty;

        [Display(Name = "Número")]
        [Required(ErrorMessage = "Informe o número.")]
        [StringLength(10, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string Numero { get; set; } = string.Empty;

        [StringLength(80, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string? Complemento { get; set; }

        [Required(ErrorMessage = "Informe o bairro.")]
        [StringLength(80, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string Bairro { get; set; } = string.Empty;

        [Display(Name = "Forma de pagamento")]
        [Required(ErrorMessage = "Escolha a forma de pagamento.")]
        [EnumDataType(typeof(FormaPagamento), ErrorMessage = "Forma de pagamento inválida.")]
        public FormaPagamento? FormaPagamento { get; set; }

        [Display(Name = "Troco para (R$)")]
        [Range(0.01, 99999.99, ErrorMessage = "Valor de troco inválido.")]
        public decimal? TrocoPara { get; set; }

        [Display(Name = "Observação")]
        [StringLength(300, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string? Observacao { get; set; }

        /// <summary>Total que o cliente viu na tela; se o preço mudar, pedimos nova confirmação.</summary>
        public decimal TotalExibido { get; set; }

        /// <summary>Resumo exibido ao lado do formulário (preenchido pelo servidor).</summary>
        public Carrinho Carrinho { get; set; } = new();
    }
}
