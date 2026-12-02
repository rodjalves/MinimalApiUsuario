using MinimalApiUsuario.DTOs;
using MinimalApiUsuario.Models;

namespace MinimalApiUsuario
{
    public class ExemplosService(ExemplosRepository repository)
    {
        public List<UsuariosDtoResponse> GetAll()
        {
            var result = repository.GetAll();

            return result.Select(item => new UsuariosDtoResponse(item.Key, item.Value.Nome, item.Value.Email, item.Value.Cargo)).ToList();
        }

        public ExemploDto? GetById(int id)
        {
            return repository.GetById(id);
        }

        public int Add(ExemploDto usuario)
        {
            return repository.Add(usuario);
        }

        public bool Update(int id, AtualizarUsuarioDto dados)
        {
            var usuario = repository.GetById(id);
            if (usuario is null)
            {
                return false;
            }

            usuario.Nome = dados.Nome;
            usuario.Email = dados.Email;

            if (dados.Cargo is not null)
            {
                usuario.Cargo = dados.Cargo;
            }

            return true;
        }

        public bool UpdateName(int id, string nome)
        {
            var usuario = repository.GetById(id);
            if (usuario is null)
            {
                return false;
            }

            usuario.Nome = nome;
            return true;
        }

        public bool Remove(int id)
        {
            return repository.Remove(id);
        }

        public sealed record UsuariosDtoResponse(int Id, string Nome, string Email, string? Cargo = null);
    }
        
}
   