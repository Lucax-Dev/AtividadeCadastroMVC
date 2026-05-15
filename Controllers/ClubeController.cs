using Microsoft.AspNetCore.Mvc;
using FUTEBOL_MVC.Models;
using FUTEBOL_MVC.Repositories;

namespace FUTEBOL_MVC.Controllers;

public class ClubeController : Controller
{
    private readonly ClubeRepository _repository;

    public ClubeController(ClubeRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Lista de Clubes";
        List<Clube> clubes = _repository.ObterClubes();
        ViewBag.TotalClubes = clubes.Count;
        return View(clubes);
    }

    [HttpGet]
    public IActionResult Cadastro()
    {
        ViewData["Title"] = "Cadastrar Novo Clube";
        return View();
    }

    [HttpPost]
    public IActionResult Cadastro(Clube c)
    {
        // 1. Pega o que veio do input name="valor"
        string notaString = Request.Form["valor"].ToString().Replace(".", ",");

        // 2. Tenta converter para número decimal
        if (decimal.TryParse(notaString, out var valorConvertido))
        {
            // 3. ATENÇÃO AQUI: Atribua ao nome correto da propriedade do seu Model
            c.ValorPatrimonio = valorConvertido;
        }

        _repository.Adicionar(c);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Deletar(int id)
    {
        _repository.Remover(id);
        return RedirectToAction("Index");
    }
}