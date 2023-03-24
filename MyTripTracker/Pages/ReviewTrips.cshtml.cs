using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyTripTrackerLibrary.Storage;
using MyTripTrackerLibrary.Model;

namespace MyTripTracker.Pages
{
    public class ReviewTripsModel : PageModel
    {
        DatabaseManager databaseManager = new DatabaseManager();
        public List<Trip> trips;

        public void OnGet()
        {
            var TR = databaseManager.GetTripRepository();
            this.trips = TR.GetAllTrips();
        }
    }
}
