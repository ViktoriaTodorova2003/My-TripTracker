using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Models
{
    public class PersonalTrip : Trip
    {
		public int? Id;
		public int? TripBudget { get; set; }
		public string People { get; set; }

		public PersonalTrip(int? id, string destination, string type, string hotel, int rating, long timestamp, int? tripBudget, string people) :
		   base(id, destination, type, hotel, rating, timestamp)
		{
			this.Id = id;
			this.TripBudget = tripBudget;
			this.People = people;

		}

		public PersonalTrip(Trip trip, int? tripBudget, string people) :
			base(trip.Id, trip.Destination, trip.Type, trip.Hotel, trip.Rating, trip.Timestamp)
		{
			this.Type = trip.Type;
			this.TripBudget = tripBudget;
			this.People = people;
		}

		public PersonalTrip() { }
	}
}
