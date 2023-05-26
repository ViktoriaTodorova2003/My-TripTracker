using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
//using MyTripTrackerLibrary.Model;

namespace MyTripTracker.Pages
{
    public class LandmarkAddedModel : PageModel
    {
		public int? tripId { get; set; }

		public void OnGet()
		{
			this.tripId = int.Parse(Request.Query["id"]);
		}
    }
}
