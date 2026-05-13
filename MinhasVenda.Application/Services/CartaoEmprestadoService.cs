using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Enums;
using MinhasVenda.Domain.Interfaces;

namespace MinhasVenda.Application.Services;

public class CartaoEmprestadoService : ICartaoEmprestadoService
{
    private readonly ICartaoEmprestadoRepository _cartaoEmprestadoRepository;

    public CartaoEmprestadoService(ICartaoEmprestadoRepository cartaoEmprestadoRepository)
    {
        _cartaoEmprestadoRepository = cartaoEmprestadoRepository;
    }

    public async Task<List<CartaoEmprestadoViewModel>> ObterTodosAsync(int? clienteId, int? cartaoId, StatusCartaoEmprestado? status)
    {
        var cartoesEmprestados = await _cartaoEmprestadoRepository.ObterComRelacionamentosAsync(clienteId, cartaoId, status);
        return cartoesEmprestados.Select(Mapear).ToList();
    }

    public async Task<CartaoEmprestadoViewModel?> ObterPorIdAsync(int id)
    {
        var cartaoEmprestado = await _cartaoEmprestadoRepository.ObterPorIdComRelacionamentosAsync(id);
        return cartaoEmprestado is null ? null : Mapear(cartaoEmprestado);
    }

    public async Task CriarAsync(CartaoEmprestadoViewModel viewModel)
    {
        var cartaoEmprestado = new CartaoEmprestado();
        Aplicar(viewModel, cartaoEmprestado);
        cartaoEmprestado.Calcular();

        await _cartaoEmprestadoRepository.AdicionarAsync(cartaoEmprestado);
        await _cartaoEmprestadoRepository.SalvarAlteracoesAsync();
    }

    public async Task AtualizarAsync(CartaoEmprestadoViewModel viewModel)
    {
        var cartaoEmprestado = await _cartaoEmprestadoRepository.ObterPorIdAsync(viewModel.Id)
            ?? throw new KeyNotFoundException("Cartao emprestado nao encontrado.");

        Aplicar(viewModel, cartaoEmprestado);
        cartaoEmprestado.Calcular();
        cartaoEmprestado.MarcarAtualizacao();

        _cartaoEmprestadoRepository.Atualizar(cartaoEmprestado);
        await _cartaoEmprestadoRepository.SalvarAlteracoesAsync();
    }

    public async Task InativarAsync(int id)
    {
        var cartaoEmprestado = await _cartaoEmprestadoRepository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException("Cartao emprestado nao encontrado.");

        cartaoEmprestado.Inativar();
        _cartaoEmprestadoRepository.Atualizar(cartaoEmprestado);
        await _cartaoEmprestadoRepository.SalvarAlteracoesAsync();
    }

    public async Task RegistrarPagamentoAsync(int id, decimal valorPagamento)
    {
        if (valorPagamento <= 0)
        {
            throw new InvalidOperationException("Informe um valor de pagamento maior que zero.");
        }

        var cartaoEmprestado = await _cartaoEmprestadoRepository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException("Cartao emprestado nao encontrado.");

        cartaoEmprestado.ValorPago += valorPagamento;
        cartaoEmprestado.Calcular();
        cartaoEmprestado.MarcarAtualizacao();

        _cartaoEmprestadoRepository.Atualizar(cartaoEmprestado);
        await _cartaoEmprestadoRepository.SalvarAlteracoesAsync();
    }

    private static void Aplicar(CartaoEmprestadoViewModel viewModel, CartaoEmprestado cartaoEmprestado)
    {
        cartaoEmprestado.ClienteId = viewModel.ClienteId;
        cartaoEmprestado.CartaoId = viewModel.CartaoId;
        cartaoEmprestado.ValorUtilizado = viewModel.ValorUtilizado;
        cartaoEmprestado.ValorPago = viewModel.ValorPago;
        cartaoEmprestado.DataUtilizacao = viewModel.DataUtilizacao;
        cartaoEmprestado.DataVencimento = viewModel.DataVencimento;
        cartaoEmprestado.Observacao = viewModel.Observacao?.Trim();
    }

    private static CartaoEmprestadoViewModel Mapear(CartaoEmprestado cartaoEmprestado)
    {
        cartaoEmprestado.Calcular();
        return new CartaoEmprestadoViewModel
        {
            Id = cartaoEmprestado.Id,
            ClienteId = cartaoEmprestado.ClienteId,
            ClienteNome = cartaoEmprestado.Cliente?.Nome,
            CartaoId = cartaoEmprestado.CartaoId,
            CartaoNome = cartaoEmprestado.Cartao?.NomeCartao,
            ValorUtilizado = cartaoEmprestado.ValorUtilizado,
            ValorPago = cartaoEmprestado.ValorPago,
            ValorRestante = cartaoEmprestado.ValorRestante,
            DataUtilizacao = cartaoEmprestado.DataUtilizacao,
            DataVencimento = cartaoEmprestado.DataVencimento,
            StatusCartaoEmprestado = cartaoEmprestado.StatusCartaoEmprestado,
            Observacao = cartaoEmprestado.Observacao,
            Ativo = cartaoEmprestado.Ativo
        };
    }
}
