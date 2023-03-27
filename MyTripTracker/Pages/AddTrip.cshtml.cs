using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;

namespace MyTripTracker.Pages
{
    public class AddTripModel : PageModel
    {
       // IStorageManager databaseManager = new DatabaseManager();
		//TripManager tripManager = new TripManager(databaseManager);

        [BindProperty]
        public Trip Trip { get; set; }
        public string Destination { get; set; }
        public string Hotel { get; set; }
        public string Landmarks { get; set; }
        public int Rating { get; set; }

        

        public void OnGet()
        {

        }

		public void OnPost()
		{
            if (ModelState.IsValid)
            {
            //    tripManager.AddTrip(this.Destination, this.Hotel, this.Landmarks, this.Rating);
/*                System.Console.WriteLine(this.Trip.Destination);
                System.Console.WriteLine(this.Trip.Hotel);
			    System.Console.WriteLine(this.Trip.Landmarks);
			    System.Console.WriteLine(this.Trip.Rating);*/
			}
		}
	}
}
