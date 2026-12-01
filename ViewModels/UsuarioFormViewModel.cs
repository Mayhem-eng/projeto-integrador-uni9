using System.ComponentModel.DataAnnotations;
using Pizzaria.Models;

namespace Pizzaria.ViewModels
{
    public class UsuarioFormViewModel
    {
        public int Id { get; set; }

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

        public PerfilUsuario Perfil { get; set; } = PerfilUsuario.Cliente;

        public bool Ativo { get; set; } = true;

        [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter de {2} a {1} caracteres.")]
        [DataType(DataType.Password)]
        public string? Senha { get; set; }
    }
}
