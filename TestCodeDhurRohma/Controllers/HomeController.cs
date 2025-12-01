using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ASPNET1sd3.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
