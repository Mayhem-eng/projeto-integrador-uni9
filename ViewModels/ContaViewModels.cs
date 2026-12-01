using System.ComponentModel.DataAnnotations;

namespace Pizzaria.ViewModels
{
    public class LoginViewModel
    {
        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a senha.")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = string.Empty;
    }

    public class CadastroViewModel
    {
        [Display(Name = "Nome completo")]
        [Required(ErrorMessage = "Informe o nome.")]
        [StringLength(100, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        [StringLength(150, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string Email { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string? Telefone { get; set; }

        [Required(ErrorMessage = "Informe a senha.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter de {2} a {1} caracteres.")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = string.Empty;

        [Display(Name = "Confirmar senha")]
        [Required(ErrorMessage = "Confirme a senha.")]
        [Compare(nameof(Senha), ErrorMessage = "As senhas não conferem.")]
        [DataType(DataType.Password)]
        public string ConfirmarSenha { get; set; } = string.Empty;
    }
}
