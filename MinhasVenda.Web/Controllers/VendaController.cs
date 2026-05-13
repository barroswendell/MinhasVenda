using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Web.Controllers;

public class VendaController : Controller
{
    private readonly IVendaService _vendaService;
    private readonly IClienteService _clienteService;
    private readonly IProdutoService _produtoService;

    public VendaController(IVendaService vendaService, IClienteService clienteService, IProdutoService produtoService)
    {
        _vendaService = vendaService;
        _clienteService = clienteService;
        _produtoService = produtoService;
    }

    public async Task<IActionResult> Index(int? clienteId, StatusVenda? status, DateTime? inicio, DateTime? fim)
    {
        ViewBag.Clientes = await ObterClientesSelectAsync(clienteId);
        ViewBag.Status = status;
        ViewBag.Inicio = inicio?.ToString("yyyy-MM-dd");
        ViewBag.Fim = fim?.ToString("yyyy-MM-dd");
        return View(await _vendaService.ObterTodosAsync(clienteId, status, inicio, fim));
    }

    public async Task<IActionResult> Create()
    {
        await CarregarClientesAsync();
        return View(new VendaViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VendaViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await CarregarListasAsync(viewModel.ClienteId, viewModel.ProdutoId);
            return View(viewModel);
        }

        try
        {
            await _vendaService.CriarAsync(viewModel);
            TempData["MensagemSucesso"] = "Venda cadastrada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarListasAsync(viewModel.ClienteId, viewModel.ProdutoId);
            return View(viewModel);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var venda = await _vendaService.ObterPorIdAsync(id);
        if (venda is null)
        {
            return NotFound();
        }

        await CarregarListasAsync(venda.ClienteId, venda.ProdutoId);
        return View(venda);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(VendaViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await CarregarListasAsync(viewModel.ClienteId, viewModel.ProdutoId);
            return View(viewModel);
        }

        try
        {
            await _vendaService.AtualizarAsync(viewModel);
            TempData["MensagemSucesso"] = "Venda atualizada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarListasAsync(viewModel.ClienteId, viewModel.ProdutoId);
            return View(viewModel);
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        var venda = await _vendaService.ObterPorIdAsync(id);
        return venda is null ? NotFound() : View(venda);
    }

    public async Task<IActionResult> RegistrarPagamento(int id)
    {
        var venda = await _vendaService.ObterPorIdAsync(id);
        if (venda is null)
        {
            return NotFound();
        }

        return View(new PagamentoViewModel
        {
            Id = venda.Id,
            Descricao = venda.ProdutoNome,
            ValorTotal = venda.ValorTotal,
            ValorPagoAtual = venda.ValorPago,
            ValorRestante = venda.ValorRestante
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarPagamento(PagamentoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        await _vendaService.RegistrarPagamentoAsync(viewModel.Id, viewModel.ValorPagamento);
        TempData["MensagemSucesso"] = "Pagamento registrado com sucesso.";
        return RedirectToAction(nameof(Details), new { id = viewModel.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Inativar(int id)
    {
        await _vendaService.InativarAsync(id);
        TempData["MensagemSucesso"] = "Venda inativada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarClientesAsync(int? selecionado = null)
    {
        await CarregarListasAsync(selecionado, null);
    }

    private async Task CarregarListasAsync(int? clienteSelecionado = null, int? produtoSelecionado = null)
    {
        ViewBag.Clientes = await ObterClientesSelectAsync(clienteSelecionado);
        var produtos = await _produtoService.ObterAtivosAsync();
        ViewBag.Produtos = new SelectList(produtos, "Id", "Nome", produtoSelecionado);
    }

    private async Task<SelectList> ObterClientesSelectAsync(int? selecionado = null)
    {
        var clientes = await _clienteService.ObterAtivosAsync();
        return new SelectList(clientes, "Id", "Nome", selecionado);
    }
}
