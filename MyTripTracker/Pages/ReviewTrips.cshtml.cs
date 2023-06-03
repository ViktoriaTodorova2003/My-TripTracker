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
        public List<BusinessTrip> trips;

        public ReviewTripsModel(TripManager tripManager)
        {
            this.tripManager = tripManager;
        }

        public void OnGet()
        {
            this.trips = this.tripManager.GetBusinessTrips();

        }
    }
}
