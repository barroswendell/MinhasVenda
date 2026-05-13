using MinhasVenda.Domain.Base;

namespace MinhasVenda.Domain.Interfaces;

public interface IRepository<T> where T : EntidadeBase
{
    Task<T?> ObterPorIdAsync(int id);
    Task<List<T>> ObterTodosAsync();
    Task AdicionarAsync(T entidade);
    void Atualizar(T entidade);
    Task<int> SalvarAlteracoesAsync();
}
