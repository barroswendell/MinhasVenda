using MinhasVenda.Domain.Entities;

namespace MinhasVenda.Domain.Interfaces;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> ObterPorLoginAsync(string login);
}
