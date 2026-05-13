using Microsoft.AspNetCore.Mvc;
using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;

namespace MinhasVenda.Web.Controllers;

public class ProdutoController : Controller
{
    private readonly IProdutoService _produtoService;

    public ProdutoController(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _produtoService.ObterAtivosAsync());
    }

    public IActionResult Create()
    {
        return View(new ProdutoViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProdutoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        await _produtoService.CriarAsync(viewModel);
        TempData["MensagemSucesso"] = "Produto cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var produto = await _produtoService.ObterPorIdAsync(id);
        return produto is null ? NotFound() : View(produto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProdutoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        await _produtoService.AtualizarAsync(viewModel);
        TempData["MensagemSucesso"] = "Produto atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var produto = await _produtoService.ObterPorIdAsync(id);
        return produto is null ? NotFound() : View(produto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Inativar(int id)
    {
        await _produtoService.InativarAsync(id);
        TempData["MensagemSucesso"] = "Produto inativado com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
