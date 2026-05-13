using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Application.Interfaces;

public interface ICartaoEmprestadoService
{
    Task<List<CartaoEmprestadoViewModel>> ObterTodosAsync(int? clienteId, int? cartaoId, StatusCartaoEmprestado? status);
    Task<CartaoEmprestadoViewModel?> ObterPorIdAsync(int id);
    Task CriarAsync(CartaoEmprestadoViewModel viewModel);
    Task AtualizarAsync(CartaoEmprestadoViewModel viewModel);
    Task InativarAsync(int id);
    Task RegistrarPagamentoAsync(int id, decimal valorPagamento);
}
