using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;
using DatabaseLibrary.Models;
using MyTripTrackerLibrary.Service;

namespace MyTripTracker.Pages
{
    public class ViewDetailsOfTripModel : PageModel
    {
		LandmarkManager landmarkManager;
		public List<Landmark> landmarks;

        public ViewDetailsOfTripModel(LandmarkManager landmarkManager)
        {
            this.landmarkManager= landmarkManager;
        }

		public void OnGet()
        {
            this.landmarks = landmarkManager.GetTripLandmarks(29);
        }
    }
}
