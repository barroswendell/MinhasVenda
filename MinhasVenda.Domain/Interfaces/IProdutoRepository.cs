using MinhasVenda.Domain.Entities;

namespace MinhasVenda.Domain.Interfaces;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<List<Produto>> ObterAtivosAsync();
}
