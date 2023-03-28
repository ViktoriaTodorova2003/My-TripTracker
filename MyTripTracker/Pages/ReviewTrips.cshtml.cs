using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DatabaseLibrary.Storage;
using MyTripTrackerLibrary.Model;
using Microsoft.AspNetCore.Authorization;

namespace MyTripTracker.Pages
{
    [Authorize]
    public class ReviewTripsModel : PageModel
    {
        DatabaseManager databaseManager = new DatabaseManager();
        public List<Trip> trips;

        public void OnGet()
        {
/*            var TR = databaseManager.GetTripRepository();
            this.trips = TR.GetAllTrips();*/
        }
    }
}
