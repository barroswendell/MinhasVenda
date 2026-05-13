using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Interfaces;

namespace MinhasVenda.Application.Services;

public class CartaoService : ICartaoService
{
    private readonly ICartaoRepository _cartaoRepository;

    public CartaoService(ICartaoRepository cartaoRepository)
    {
        _cartaoRepository = cartaoRepository;
    }

    public async Task<List<CartaoViewModel>> ObterTodosAsync()
    {
        var cartoes = await _cartaoRepository.ObterTodosAsync();
        return cartoes.Select(Mapear).OrderBy(c => c.NomeCartao).ToList();
    }

    public async Task<List<CartaoViewModel>> ObterAtivosAsync()
    {
        var cartoes = await _cartaoRepository.ObterAtivosAsync();
        return cartoes.Select(Mapear).OrderBy(c => c.NomeCartao).ToList();
    }

    public async Task<CartaoViewModel?> ObterPorIdAsync(int id)
    {
        var cartao = await _cartaoRepository.ObterPorIdAsync(id);
        return cartao is null ? null : Mapear(cartao);
    }

    public async Task CriarAsync(CartaoViewModel viewModel)
    {
        Validar(viewModel);

        var cartao = new Cartao();
        Aplicar(viewModel, cartao);

        await _cartaoRepository.AdicionarAsync(cartao);
        await _cartaoRepository.SalvarAlteracoesAsync();
    }

    public async Task AtualizarAsync(CartaoViewModel viewModel)
    {
        Validar(viewModel);

        var cartao = await _cartaoRepository.ObterPorIdAsync(viewModel.Id)
            ?? throw new KeyNotFoundException("Cartao nao encontrado.");

        Aplicar(viewModel, cartao);
        cartao.MarcarAtualizacao();

        _cartaoRepository.Atualizar(cartao);
        await _cartaoRepository.SalvarAlteracoesAsync();
    }

    public async Task InativarAsync(int id)
    {
        var cartao = await _cartaoRepository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException("Cartao nao encontrado.");

        cartao.Inativar();
        _cartaoRepository.Atualizar(cartao);
        await _cartaoRepository.SalvarAlteracoesAsync();
    }

    private static void Validar(CartaoViewModel viewModel)
    {
        if (string.IsNullOrWhiteSpace(viewModel.NomeCartao))
        {
            throw new InvalidOperationException("Informe o nome do cartao.");
        }
    }

    private static void Aplicar(CartaoViewModel viewModel, Cartao cartao)
    {
        cartao.NomeCartao = viewModel.NomeCartao.Trim();
        cartao.Bandeira = viewModel.Bandeira?.Trim();
        cartao.Limite = viewModel.Limite;
        cartao.DiaFechamento = viewModel.DiaFechamento;
        cartao.DiaVencimento = viewModel.DiaVencimento;
        cartao.Observacao = viewModel.Observacao?.Trim();
    }

    private static CartaoViewModel Mapear(Cartao cartao)
    {
        return new CartaoViewModel
        {
            Id = cartao.Id,
            NomeCartao = cartao.NomeCartao,
            Bandeira = cartao.Bandeira,
            Limite = cartao.Limite,
            DiaFechamento = cartao.DiaFechamento,
            DiaVencimento = cartao.DiaVencimento,
            Observacao = cartao.Observacao,
            Ativo = cartao.Ativo
        };
    }
}
