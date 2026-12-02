using Microsoft.AspNetCore.Components.Routing;

namespace MinimalApiUsuario.Models
{
    public class Usuario
    {
       public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
        public DateTime CriadoEm { get; set; }
        public DateTime AtualizadoEm { get; set; }
        public string? Cargo { get; set; }
        public List<string>? UsuariosAutorizados { get; set; }
    }

}
