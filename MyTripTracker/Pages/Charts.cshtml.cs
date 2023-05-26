using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
//using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;
using DatabaseLibrary.Models;

namespace MyTripTracker.Pages
{
	[Authorize]
	public class ChartsModel : PageModel
    {
        TripManager tripManager;
        public List<Trip> highestRatedTrips = new List<Trip>();

		public ChartsModel(TripManager tripManager)
		{
			this.tripManager = tripManager;
		}

		public void OnGet()
        {
             foreach (Trip t in tripManager.GetTopRatedTrips())
            {
                highestRatedTrips.Add(t);
            }

		}
    }
}
