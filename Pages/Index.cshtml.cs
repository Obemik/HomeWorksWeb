using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

public class IndexModel : PageModel
{
    [BindProperty]
    public EventRegistration Registration { get; set; }

    public bool IsSubmitted { get; set; }

    public List<SelectListItem> TicketTypes { get; set; }

    public void OnGet()
    {
        LoadTicketTypes();
        IsSubmitted = false;
    }

    public IActionResult OnPost()
    {
        LoadTicketTypes();

        if (!ModelState.IsValid)
        {
            IsSubmitted = false;
            return Page();
        }

        IsSubmitted = true;
        return Page();
    }

    private void LoadTicketTypes()
    {
        TicketTypes = Enum.GetValues(typeof(TicketType))
            .Cast<TicketType>()
            .Select(t => new SelectListItem
            {
                Value = t.ToString(),
                Text = t.ToString()
            })
            .ToList();
    }
}