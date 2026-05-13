using MinhasVenda.Domain.Entities;

namespace MinhasVenda.Domain.Interfaces;

public interface ICartaoRepository : IRepository<Cartao>
{
    Task<List<Cartao>> ObterAtivosAsync();
}
