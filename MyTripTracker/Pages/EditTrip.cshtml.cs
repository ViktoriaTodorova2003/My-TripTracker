using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyTripTracker.Pages
{
    public class EditTripModel : PageModel
    {
		[BindProperty(SupportsGet = true)]
		public int id { get; set; }

		public void OnGet()
        {
        }
    }
}
