using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
//using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;
using DatabaseLibrary.Models;
//using MyTripTrackerLibrary.Service;

namespace MyTripTracker.Pages
{
    public class ViewDetailsOfTripModel : PageModel
    {
		LandmarkManager landmarkManager;
		public int tripId { get; set; }
		public List<Landmark> landmarks;

        public ViewDetailsOfTripModel(LandmarkManager landmarkManager)
        {
            this.landmarkManager= landmarkManager;
        }

		public void OnGet()
        {
			var id = Request.Query["id"];
			this.tripId = int.Parse(id);
			this.landmarks = landmarkManager.GetTripLandmarks(int.Parse(id));
		}
    }
}
