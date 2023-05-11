using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;
using Microsoft.AspNetCore.Authorization;
using MyTripTrackerLibrary.EventHandlers;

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
		public Conference Conference { get; set; }

		public void OnGet()
		{

		}

		public IActionResult OnPost()
		{
			if (ModelState.IsValid || true)
			{
				//string redirectTo;
				if (this.Trip.Type == "bussines_trip")
				{
					tripManager.Conference = this.Conference;
					AddConferenceHandler bussinesTripHandler = new AddConferenceHandler();
					tripManager.StartPostProcessing += bussinesTripHandler.AddConference;
				}

				Trip trip = tripManager.AddTrip(User.FindFirst("id").Value, this.Trip);
				System.Console.WriteLine(this.Trip.Destination);
				System.Console.WriteLine(this.Trip.Hotel);
				System.Console.WriteLine(this.Trip.Rating);

				return new RedirectToPageResult("/AddLandmarks", new { id = trip.Id.ToString() });
			}
			return Page();
		}
	}
}