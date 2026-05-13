using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Application.Interfaces;

public interface IEmprestimoService
{
    Task<List<EmprestimoViewModel>> ObterTodosAsync(int? clienteId, StatusEmprestimo? status, DateTime? inicio, DateTime? fim);
    Task<EmprestimoViewModel?> ObterPorIdAsync(int id);
    Task CriarAsync(EmprestimoViewModel viewModel);
    Task AtualizarAsync(EmprestimoViewModel viewModel);
    Task InativarAsync(int id);
    Task RegistrarPagamentoAsync(int id, decimal valorPagamento);
}
