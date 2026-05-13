using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Domain.Interfaces;

public interface ICartaoEmprestadoRepository : IRepository<CartaoEmprestado>
{
    Task<List<CartaoEmprestado>> ObterComRelacionamentosAsync(int? clienteId, int? cartaoId, StatusCartaoEmprestado? status);
    Task<CartaoEmprestado?> ObterPorIdComRelacionamentosAsync(int id);
    Task<List<CartaoEmprestado>> ObterVencidosAsync();
}
