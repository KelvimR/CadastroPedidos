using Microsoft.AspNetCore.Mvc;

namespace CadastroPedidos.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
