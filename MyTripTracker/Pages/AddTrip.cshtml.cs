using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;
using Microsoft.AspNetCore.Authorization;

namespace MyTripTracker.Pages
{
    [Authorize]
    public class AddTripModel : PageModel
    {
        TripManager tripManager;
        int? userId = null;
        public AddTripModel(TripManager tripManager)
        {
            this.tripManager = tripManager;
        }

        [BindProperty]
        public Trip Trip { get; set; }

		[BindProperty]
		public string Conference { get; set; }

		public void OnGet()
        {

        }

		public IActionResult OnPost()
		{

			if (ModelState.IsValid || true)
			{
				/*Trip newTrip = tripManager.AddTrip(this.Trip.Destination, this.Trip.Hotel, this.Trip.Rating);*/
				string redirectTo;

				if (this.Trip.Type == "bussines_trip")
				{
					BusinessTrip newTrip = tripManager.AddBussinesTrip(User.FindFirst("id").Value, this.Trip.Destination, this.Trip.Hotel, this.Trip.Rating, this.Conference);
					redirectTo = newTrip.Id.ToString();
				}
				else
				{
					Trip newTrip = tripManager.AddTrip(User.FindFirst("id").Value, this.Trip.Destination, this.Trip.Hotel, this.Trip.Rating);
					redirectTo = newTrip.Id.ToString();
				}

				System.Console.WriteLine(this.Trip.Destination);
				System.Console.WriteLine(this.Trip.Hotel);
				System.Console.WriteLine(this.Trip.Rating);

				return new RedirectToPageResult("/AddLandmarks", new { id = redirectTo });
			}
			return Page();


		}
	}
}
