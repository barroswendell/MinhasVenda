using Microsoft.AspNetCore.Mvc;
using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;

namespace MinhasVenda.Web.Controllers;

public class ClienteController : Controller
{
    private readonly IClienteService _clienteService;

    public ClienteController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _clienteService.ObterAtivosAsync());
    }

    public IActionResult Create()
    {
        return View(new ClienteViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClienteViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        await _clienteService.CriarAsync(viewModel);
        TempData["MensagemSucesso"] = "Cliente cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var cliente = await _clienteService.ObterPorIdAsync(id);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ClienteViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        await _clienteService.AtualizarAsync(viewModel);
        TempData["MensagemSucesso"] = "Cliente atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var cliente = await _clienteService.ObterPorIdAsync(id);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Inativar(int id)
    {
        await _clienteService.InativarAsync(id);
        TempData["MensagemSucesso"] = "Cliente inativado com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
