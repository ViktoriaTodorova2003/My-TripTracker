using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyTripTrackerLibrary.Service;

namespace MyTripTracker.Pages
{
    public class DeleteTripModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public int id { get; set; }
        public string? error { get; set; }
        protected TripManager tripManager;

        public DeleteTripModel(TripManager tripManager)
        {
            this.tripManager = tripManager;
        }
        public void OnGet()
        {
            /*try
            {*/
                this.error = null;
                tripManager.DeleteTrip(this.id);
            /*}
            catch (Exception ex)
            {
                this.error = ex.ToString();
            }*/
        }
    }
}
