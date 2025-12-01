using Microsoft.AspNetCore.Mvc;

namespace ASPNET1sd3.Controllers
{
    public class ReverseController : Controller
    {
        public IActionResult Index(string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                char[] charArray = text.ToCharArray();
                Array.Reverse(charArray);
                ViewBag.ReversedText = new string(charArray);
            }
            return View();
        }
    }
}
