using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        ViewData["Message"] = "Seja bem-vindo às definições de política de privacidade de nossa instituição!";
        return View();
    }

    public IActionResult Contact()
    {
        ViewData["Title"] = "Contato";
        return View();
    }
}
