using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyTripTrackerLibrary.Model;

namespace MyTripTracker.Pages
{
    public class LandmarkAddedModel : PageModel
    {
        [BindProperty]
        public Landmark Landmark { get; set; }
        public Trip trip { get; }
        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
			return new RedirectToPageResult("/AddLandmark", new { id = trip.Id.ToString() });
		}
    }
}
