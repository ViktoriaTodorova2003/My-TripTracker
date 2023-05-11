using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Model
{
    public class BusinessTrip : Trip
    {
		private string Conference { get; set; }

		public BusinessTrip(int? id, string destination, string hotel, int rating, string conference)
		{
			this.Id = id;
			Destination = destination;
			Hotel = hotel;
			Rating = rating;
			Conference = conference;
		}

	}
}
