using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EventRegistrationApp.Models;

namespace EventRegistrationApp.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public EventRegistration Registration { get; set; }

        public bool IsSubmitted { get; set; }

        public void OnGet()
        {
            IsSubmitted = false;
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            IsSubmitted = true;
            return Page();
        }
    }
}