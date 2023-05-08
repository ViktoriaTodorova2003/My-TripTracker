using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using MyTripTrackerLibrary.Service;
using MyTripTrackerLibrary.Model;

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
        public Landmark Landmark { get; set; }

        public void OnGet()
        {
			/*      PageContext.HttpContext.Request.Query["tripId"];*/
			var tripId = Request.Query["id"];
		}

        public void OnPost()
        {
            if (ModelState.IsValid || true)
            {
                System.Console.WriteLine(this.Landmark.Name);
                System.Console.WriteLine(this.Landmark.TripId);
                landmarkManager.AddLandmark(this.Landmark.Name, this.Landmark.TripId);
                
            }
        }
    }
}
