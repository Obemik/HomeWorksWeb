using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace YourProjectName.Pages
{
    public class RegistrationModel : PageModel
    {
        [BindProperty]
        public PlayerRegistration Player { get; set; }

        public bool IsSubmitted { get; set; }

        public void OnGet()
        {
            IsSubmitted = false;
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                IsSubmitted = false;
                return Page();
            }

            IsSubmitted = true;
            return Page();
        }
    }
}