using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Application.Interfaces;

public interface IVendaService
{
    Task<List<VendaViewModel>> ObterTodosAsync(int? clienteId, StatusVenda? status, DateTime? inicio, DateTime? fim);
    Task<VendaViewModel?> ObterPorIdAsync(int id);
    Task CriarAsync(VendaViewModel viewModel);
    Task AtualizarAsync(VendaViewModel viewModel);
    Task InativarAsync(int id);
    Task RegistrarPagamentoAsync(int id, decimal valorPagamento);
}
