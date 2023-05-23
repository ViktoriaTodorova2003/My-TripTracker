using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Model
{
	public class Review
	{
		public int? Id { get; set; }
		public string Description { get; set; }
		public int Rating { get; set; }
		public int TripId { get; set; }

		public Review() { }

		public Review(int? id, string description, int rating, int tripId)
		{
			Id = id;
			Description = description;
			Rating = rating;
			TripId = tripId;
				
		}
	}
}
