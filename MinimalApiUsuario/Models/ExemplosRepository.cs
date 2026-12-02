using MinimalApiUsuario.DTOs;

namespace MinimalApiUsuario.Models
{
    public class ExemplosRepository(Dictionary<int, ExemploDto> repository)
    {
        public IEnumerable<KeyValuePair<int, ExemploDto>> GetAll()
        {
            return repository;
        }

        public ExemploDto? GetById(int id)
        {
            return repository.GetValueOrDefault(id);
        }

        public int Add(ExemploDto usuario)
        {
            var id = repository.Keys.DefaultIfEmpty(0).Max() + 1;
            repository.Add(id, usuario);
            return id;
        }

        public bool Remove(int id)
        {
            return repository.Remove(id);
        }
    }
}
