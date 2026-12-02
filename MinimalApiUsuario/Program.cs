using MinimalApiUsuario.DTOs;
using MinimalApiUsuario.Endpoints;
using MinimalApiUsuario.Middlewares;
using MinimalApiUsuario.Models;

namespace MinimalApiUsuario
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var bancoDados = new Dictionary<int, ExemploDto>();
            builder.Services.AddSingleton(bancoDados);
            builder.Services.AddSingleton<ExemplosRepository>();
            builder.Services.AddSingleton<ExemplosService>();

            var app = builder.Build();

            app.UseMiddleware<ValidarSenhaMiddleware>();
            
            app.MapUsuariosEndpoints();
            bancoDados.Add(1, new ExemploDto("Maria Clara", "mariaclara@gmail.com", "123456", "Desenvolvedor"));
            bancoDados.Add(2, new ExemploDto("Pietro Mansur", "pietrom@icloud.com", "743621", "Gerente de Projetos"));

            app.Run();
        }            
    }
}
