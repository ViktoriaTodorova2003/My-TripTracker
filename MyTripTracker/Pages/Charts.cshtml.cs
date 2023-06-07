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
        TripProcessor tripProcessor;
        public List<Trip> highestRatedTrips = new List<Trip>();

		public ChartsModel(TripManager tripManager, TripProcessor tripProcessor)
		{
			this.tripManager = tripManager;
            this.tripProcessor = tripProcessor;
		}

		public void OnGet()
        {
            List<Trip>? trips = tripManager.TopThreeRecentTrips(int.Parse(User.FindFirst("id").Value));

            if (trips != null)
            {
				foreach (Trip t in trips)
				{
					highestRatedTrips.Add(t);
				}

			}

		}
    }
}
