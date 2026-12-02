using Microsoft.AspNetCore.Mvc;
using MinimalApiUsuario.DTOs;
using MinimalApiUsuario.Filters;

namespace MinimalApiUsuario.Endpoints
{
    public static class UsuariosEndpoints
    {
        public static RouteGroupBuilder MapUsuariosEndpoints(
            this IEndpointRouteBuilder app)
        {
            var grupoUsuarios = app.MapGroup("/usuarios")
                .AddEndpointFilter<LogEndpointFilter>();


            grupoUsuarios.MapGet("/", ([FromServices] ExemplosService service) =>
                Results.Ok(service.GetAll()));

            grupoUsuarios.MapGet("/{id}", (int id, [FromServices] ExemplosService service) =>
            {
                var usuario = service.GetById(id);
                return usuario is null
                    ? Results.NotFound()
                    : Results.Ok(new { Id = id, usuario.Nome, usuario.Email, usuario.Senha, usuario.Cargo });
            });

            grupoUsuarios.MapPost("", ([FromServices] ExemplosService service, [FromBody] ExemploDto usuario) =>
            {
                var id = service.Add(usuario);

                return Results.Created($"/usuarios/{id}", new
                {
                    Id = id,
                    usuario.Nome,
                    usuario.Email,
                    usuario.Senha,
                    usuario.Cargo
                });
            });

            grupoUsuarios.MapPut("/{id}", (int id, AtualizarUsuarioDto dados, [FromServices] ExemplosService service) =>
            {
                if (!service.Update(id, dados))
                {
                    return Results.NotFound();
                }

                var usuario = service.GetById(id)!;

                return Results.Ok(new
                {
                    Id = id,
                    usuario.Nome,
                    usuario.Email,
                    usuario.Senha,
                    usuario.Cargo
                });
            });

            grupoUsuarios.MapPatch("/{id}", (int id, ExemploDto dto, [FromServices] ExemplosService service) =>
            {
                if (string.IsNullOrWhiteSpace(dto.Nome))
                {
                    return Results.BadRequest();
                }

                if (!service.UpdateName(id, dto.Nome))
                {
                    return Results.NotFound();
                }

                var usuario = service.GetById(id)!;
                return Results.Ok(new { Id = id, usuario.Nome, usuario.Email, usuario.Senha, usuario.Cargo });
            });

            grupoUsuarios.MapDelete("/{id}", (int id, [FromServices] ExemplosService service) =>
            {
                service.Remove(id);
                return Results.NoContent();
            });

            return grupoUsuarios;
        }
    }
}
