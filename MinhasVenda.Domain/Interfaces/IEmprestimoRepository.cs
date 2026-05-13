using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Domain.Interfaces;

public interface IEmprestimoRepository : IRepository<Emprestimo>
{
    Task<List<Emprestimo>> ObterComClienteAsync(int? clienteId, StatusEmprestimo? status, DateTime? inicio, DateTime? fim);
    Task<Emprestimo?> ObterPorIdComClienteAsync(int id);
    Task<List<Emprestimo>> ObterVencidosAsync();
}
