using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using contadorDeCliques.Models;

namespace contadorDeCliques.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private static int _contadorDeCliques = 0;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var model = new ContadorModel
        {
            Cliques = _contadorDeCliques
        };
        return View(model);
    }

    [HttpPost]
    public IActionResult Contar()
    {
        _contadorDeCliques++;
        return RedirectToAction("Index");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}