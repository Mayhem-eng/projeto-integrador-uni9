namespace Pizzaria.Models
{
    public enum PerfilUsuario
    {
        Cliente = 0,
        Administrador = 1
    }

    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
        public string? Telefone { get; set; }
        public PerfilUsuario Perfil { get; set; } = PerfilUsuario.Cliente;
        public bool Ativo { get; set; } = true;
        public DateTime CriadoEm { get; set; }
    }
}
