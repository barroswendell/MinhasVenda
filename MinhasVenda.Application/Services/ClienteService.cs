using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Interfaces;

namespace MinhasVenda.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<List<ClienteViewModel>> ObterTodosAsync()
    {
        var clientes = await _clienteRepository.ObterTodosAsync();
        return clientes.Select(Mapear).OrderBy(c => c.Nome).ToList();
    }

    public async Task<List<ClienteViewModel>> ObterAtivosAsync()
    {
        var clientes = await _clienteRepository.ObterAtivosAsync();
        return clientes.Select(Mapear).OrderBy(c => c.Nome).ToList();
    }

    public async Task<ClienteViewModel?> ObterPorIdAsync(int id)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(id);
        return cliente is null ? null : Mapear(cliente);
    }

    public async Task CriarAsync(ClienteViewModel viewModel)
    {
        Validar(viewModel);

        var cliente = new Cliente
        {
            Nome = viewModel.Nome.Trim(),
            Telefone = viewModel.Telefone?.Trim()
        };

        await _clienteRepository.AdicionarAsync(cliente);
        await _clienteRepository.SalvarAlteracoesAsync();
    }

    public async Task AtualizarAsync(ClienteViewModel viewModel)
    {
        Validar(viewModel);

        var cliente = await _clienteRepository.ObterPorIdAsync(viewModel.Id)
            ?? throw new KeyNotFoundException("Cliente nao encontrado.");

        cliente.Nome = viewModel.Nome.Trim();
        cliente.Telefone = viewModel.Telefone?.Trim();
        cliente.MarcarAtualizacao();

        _clienteRepository.Atualizar(cliente);
        await _clienteRepository.SalvarAlteracoesAsync();
    }

    public async Task InativarAsync(int id)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException("Cliente nao encontrado.");

        cliente.Inativar();
        _clienteRepository.Atualizar(cliente);
        await _clienteRepository.SalvarAlteracoesAsync();
    }

    private static void Validar(ClienteViewModel viewModel)
    {
        if (string.IsNullOrWhiteSpace(viewModel.Nome))
        {
            throw new InvalidOperationException("Informe o nome do cliente.");
        }
    }

    private static ClienteViewModel Mapear(Cliente cliente)
    {
        return new ClienteViewModel
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Telefone = cliente.Telefone,
            Ativo = cliente.Ativo
        };
    }
}
