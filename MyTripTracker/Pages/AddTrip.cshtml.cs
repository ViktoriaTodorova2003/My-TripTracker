using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
//using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;
using Microsoft.AspNetCore.Authorization;
using MyTripTrackerLibrary.EventHandlers;
using DatabaseLibrary.Models;

namespace MyTripTracker.Pages
{
	[Authorize]
	public class AddTripModel : PageModel
	{
		TripManager tripManager;
		ConferenceManager conferenceManager;

		int? userId = null;
		public AddTripModel(TripManager tripManager, ConferenceManager conferenceManager)
		{
			this.tripManager = tripManager;
			this.conferenceManager = conferenceManager;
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
			if (ModelState.IsValid )
			{
				//string redirectTo;
				if (this.Trip.Type == "bussines_trip")
				{
					tripManager.Conference = this.Conference;
					AddConferenceHandler bussinesTripHandler = new AddConferenceHandler(this.conferenceManager, this.tripManager);
					tripManager.StartPostProcessing += bussinesTripHandler.AddConference;
				}

				Trip trip = tripManager.AddTrip(User.FindFirst("id").Value, this.Trip);
				System.Console.WriteLine(this.Trip.Destination);
				System.Console.WriteLine(this.Trip.Hotel);
				System.Console.WriteLine(this.Trip.Rating);
				System.Console.WriteLine("timestamp: " + this.Trip.Timestamp);

				return new RedirectToPageResult("/AddLandmarks", new { id = trip.Id.ToString() });
			}
			return Page();
		}
	}
}