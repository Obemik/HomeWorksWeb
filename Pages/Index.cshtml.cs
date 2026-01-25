using Microsoft.AspNetCore.Mvc.RazorPages;
using HomeWorksWeb.Models;

namespace HomeWorksWeb.Pages
{
    public class IndexModel : PageModel
    {
        public DrinkInfo DrinkOfDay { get; set; }

        public void OnGet()
        {
            DrinkOfDay = new DrinkInfo
            {
                Name = "Капучино з корицею",
                Description = "Ніжний капучино з додаванням натуральної кориці та молочною піною",
                Price = 65
            };
        }
    }
}