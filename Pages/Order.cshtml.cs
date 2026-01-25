using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HomeWorksWeb.Pages
{
    public class OrderModel : PageModel
    {
        [BindProperty]
        public string CustomerName { get; set; }

        [BindProperty]
        public string SelectedDrink { get; set; }

        [BindProperty]
        public string Comment { get; set; }

        public bool IsOrderSubmitted { get; set; }

        public void OnGet()
        {
            IsOrderSubmitted = false;
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            IsOrderSubmitted = true;
            return Page();
        }
    }
}