//using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Models;


namespace MyTripTrackerLibrary.EventHandlers
{
	public class AddConferenceHandler
	{
		private ConferenceManager conferenceManager;
		private TripManager tripMnager;
		public AddConferenceHandler(ConferenceManager conferenceManager, TripManager tripManager)
		{
			this.conferenceManager = conferenceManager;
			this.tripMnager = tripManager;
		}

		public int? AddConference(Conference conference, int? tripId)
		{
			int? conferneceId = this.conferenceManager.AddConference(conference);
			this.tripMnager.UpdateTripConference(tripId, conferneceId);
			return conferneceId;
		}
	}
}

