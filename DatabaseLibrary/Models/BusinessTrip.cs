using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Models;

namespace DatabaseLibrary.Models
{
	public class BusinessTrip : Trip
	{
		public int? Id { get; set; }
		public string ConferenceName { get; set; }
		public string ConferenceTopic { get; set; }
		public string ConferenceVenue { get; set; }

		public BusinessTrip(int? id, string destination, string type, string hotel, int rating, long timestamp, string conferenceName, string ConferenceTopic, string ConferenceVenue) :
		   base(id, destination, type, hotel, rating, timestamp)
		{
			this.Id = id;
			this.ConferenceName = conferenceName;
			this.ConferenceTopic = ConferenceTopic;
			this.ConferenceVenue = ConferenceVenue;
		}

		public BusinessTrip(Trip trip, string conferenceName, string ConferenceTopic, string ConferenceVenue) :
			base(trip.Id, trip.Destination, trip.Type, trip.Hotel, trip.Rating, trip.Timestamp)
		{
			this.Type = trip.Type;
			this.ConferenceName = conferenceName;
			this.ConferenceTopic = ConferenceTopic;
			this.ConferenceVenue = ConferenceVenue;
		}
		public BusinessTrip() { }

	}
}