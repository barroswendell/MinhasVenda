using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Domain.Interfaces;

public interface IVendaRepository : IRepository<Venda>
{
    Task<List<Venda>> ObterComClienteAsync(int? clienteId, StatusVenda? status, DateTime? inicio, DateTime? fim);
    Task<Venda?> ObterPorIdComClienteAsync(int id);
    Task<List<Venda>> ObterVencidasAsync();
}
