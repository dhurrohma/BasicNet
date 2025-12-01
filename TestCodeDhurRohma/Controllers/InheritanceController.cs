using Microsoft.AspNetCore.Mvc;
using ASPNET1sd3.Models;

namespace ASPNET1sd3.Controllers
{
    public class InheritanceController : Controller
    {
        public IActionResult Index(string numbers, string actionType)
        {
            if (string.IsNullOrEmpty(numbers) || string.IsNullOrEmpty(actionType))
            {
                return View();
            }

            var numberList = numbers.Split(',').Select(n => int.Parse(n.Trim())).ToList();

            BaseClass logic;

            switch (actionType.ToLower())
            {
                case "even":
                    logic = new EvenClass();
                    break;
                case "odd":
                    logic = new OddClass();
                    break;
                case "prime":
                    logic = new PrimeClass();
                    break;
                default:
                    logic = new BaseClass();
                    break;
            }

            var result = logic.Find(numberList);
            ViewBag.Result = string.Join(", ", result);

            return View();
        }
    }
}
