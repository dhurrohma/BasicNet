using Microsoft.AspNetCore.Mvc;

namespace ASPNET1sd3.Controllers
{
    public class CountCharactersController : Controller
    {
        public Dictionary<char, int> CountCharacters(string input)
        {
            var characterCount = new Dictionary<char, int>();
            if (!string.IsNullOrEmpty(input))
            {
                foreach (char c in input)
                {
                    if (c == ' ') continue;

                    if (characterCount.ContainsKey(c))
                    {
                        characterCount[c]++;
                    }
                    else
                    {
                        characterCount[c] = 1;
                    }
                }
            }
            return characterCount;
        }

        public IActionResult Index(string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                text = text.ToLower();
                var result = CountCharacters(text);
                ViewBag.CharacterCount = result;
            }
            return View();
        }
    }
}
