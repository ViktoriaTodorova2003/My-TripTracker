using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyTripTrackerLibrary.Storage;

namespace MyTripTracker.Pages
{
    public class ReviewTripsModel : PageModel
    {
        DatabaseManager databaseManager = new DatabaseManager();

        public void OnGet()
        {
            databaseManager.GetAllTrips();
        }
    }
}
