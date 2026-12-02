namespace MinimalApiUsuario.DTOs
{
    public class AtualizarUsuarioDto(string Nome, string Email, string? Cargo = null)
    {
        public string Nome { get; set; } = Nome;
        public string Email { get; set; } = Email;
        public string? Cargo { get; set; } = Cargo;
    }
}
