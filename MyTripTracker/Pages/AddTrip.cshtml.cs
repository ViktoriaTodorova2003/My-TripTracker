using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
//using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;
using Microsoft.AspNetCore.Authorization;
using MyTripTrackerLibrary.EventHandlers;
using DatabaseLibrary.Models;
using MyTripTrackerLibrary.Exceptions;

namespace MyTripTracker.Pages
{
	[Authorize]
	public class AddTripModel : PageModel
	{
		TripManager tripManager;
		//ConferenceManager conferenceManager;

		int? userId = null;

		public AddTripModel(TripManager tripManager /*ConferenceManager conferenceManager*/)
		{
			this.tripManager = tripManager;
			//this.conferenceManager = conferenceManager;
		}

		[BindProperty]
		public Trip Trip { get; set; }

		[BindProperty]
		public string? ConferenceName { get; set; }

		[BindProperty]
		public string? ConferenceTopic { get; set; }

		[BindProperty]
		public string? ConferenceVenue { get; set; }

		public string? ErrorMessage { get; set; }

		public void OnGet()
		{

		}

		public IActionResult OnPost()
		{

			Trip trip;
			BusinessTrip businessTrip;
			this.ErrorMessage = null;

			if (ModelState.IsValid)
			{
				try
				{
					if (this.Trip.Type == "bussines_trip")
					{
						AddBusinessTripHandler bussinesTripHandler = new AddBusinessTripHandler();
						tripManager.PostProcessor += bussinesTripHandler.HandleAddBussinesTrip;
						businessTrip = new BusinessTrip(this.Trip, this.ConferenceName, this.ConferenceTopic, this.ConferenceVenue);
						
						trip = tripManager.AddTrip(User.FindFirst("id").Value, businessTrip);
						return new RedirectToPageResult("/AddLandmarks", new { id = trip.Id.ToString() });
					}
					else if (this.Trip.Type == "private_trip")
					{
						AddPrivateTripHandler privateTripHandler = new AddPrivateTripHandler();
						tripManager.PostProcessor += privateTripHandler.HandleAddPrivateTrip;
						trip = tripManager.AddTrip(User.FindFirst("id").Value, this.Trip);
						return new RedirectToPageResult("/AddLandmarks", new { id = trip.Id.ToString() });
					}
					else
					{
						// Error Message
						this.ErrorMessage = "Incorrect Trip Type";
						Console.WriteLine("debug 0");
						// Stay to current page
					}
				}
				catch (ObjectCreationFailedException creationFailed)
				{
					this.ErrorMessage = creationFailed.Message;
					Console.WriteLine("debug 1");
					Console.WriteLine(creationFailed.Message);
				}
				catch (Exception exception)
				{
					// Error Message ? Hide system message from client? 
					this.ErrorMessage = "Something Went Wrong?";
					Console.WriteLine("debug 2");
					// Stay to current page

				}
			}
			return Page();

		  /*if (ModelState.IsValid )
			{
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
			return Page();*/
		}
	}
}