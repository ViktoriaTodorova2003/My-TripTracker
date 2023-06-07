using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DatabaseLibrary.Storage;
//using MyTripTrackerLibrary.Model;
using Microsoft.AspNetCore.Authorization;
using MyTripTrackerLibrary.Service;
using DatabaseLibrary.Models;

namespace MyTripTracker.Pages
{
    [Authorize]
    public class ReviewTripsModel : PageModel
    {
        TripManager tripManager;
        public List<BusinessTrip> businessTrips;
        public List<PersonalTrip> personalTrips;

        public ReviewTripsModel(TripManager tripManager)
        {
            this.tripManager = tripManager;
        }

        public void OnGet()
        {
            this.businessTrips = this.tripManager.GetBusinessTrips(int.Parse(User.FindFirst("id").Value));
			this.personalTrips = this.tripManager.GetPersonalTrips(int.Parse(User.FindFirst("id").Value));

		}
    }
}
