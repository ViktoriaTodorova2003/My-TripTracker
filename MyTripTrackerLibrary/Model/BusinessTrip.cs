using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Models;

namespace MyTripTrackerLibrary.Model
{
	public class BusinessTrip : Trip
	{
		public Conference Conference { get; set; }

		public BusinessTrip(int? id, string destination, string hotel, int rating, Conference conference)
		{
			this.Id = id;
			Destination = destination;
			Hotel = hotel;
			Rating = rating;
			Conference = conference;
		}

	}
}