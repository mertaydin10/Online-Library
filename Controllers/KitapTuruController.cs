using Microsoft.AspNetCore.Mvc;

namespace WebApp1.Controllers
{
    public class KitapTuruController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
