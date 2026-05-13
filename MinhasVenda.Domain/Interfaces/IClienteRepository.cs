using MinhasVenda.Domain.Entities;

namespace MinhasVenda.Domain.Interfaces;

public interface IClienteRepository : IRepository<Cliente>
{
    Task<List<Cliente>> ObterAtivosAsync();
}
