using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using MyTripTrackerLibrary.Service;
//using MyTripTrackerLibrary.Model;
using DatabaseLibrary.Models;

namespace MyTripTracker.Pages
{
    [Authorize]
    public class AddLandmarksModel : PageModel
    {
        LandmarkManager landmarkManager;
        //int? userId = null;

        public AddLandmarksModel(LandmarkManager landmarkManager)
        {
            this.landmarkManager = landmarkManager;
        }

        [BindProperty]
        public int tripId { get; set; }
		[BindProperty]
		public Landmark Landmark { get; set; }

        public void OnGet()
        {
			this.tripId = int.Parse(Request.Query["id"]);
		}

        public IActionResult OnPost()
        {
            if (ModelState.IsValid || true)
            {
				this.Landmark.TripId = this.tripId;
				System.Console.WriteLine(this.Landmark.Name);
                System.Console.WriteLine(this.Landmark.TripId);
                Landmark landmark = landmarkManager.AddLandmark(this.Landmark.Name, this.Landmark.TripId);

				return new RedirectToPageResult("/LandmarkAdded", new { id = this.tripId });
			}
			return Page();
		}
    }
}
