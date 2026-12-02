namespace MinimalApiUsuario.DTOs
{
    public class ExemploDto(string Nome, string Email, string Senha, string Cargo)
    {
        public string Nome { get; set; } = Nome;
        public string Email { get; set; } = Email;
        public string Senha { get; set; } = Senha;
        public string Cargo { get; set; } = Cargo;
    }
}
