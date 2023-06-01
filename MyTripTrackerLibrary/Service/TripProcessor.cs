//using MyTripTrackerLibrary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Models;

namespace MyTripTrackerLibrary.Service
{
	public class TripProcessor
	{

		public List<Trip> GetHighestRatedTrips(List<Trip> trips)
		{
			trips.Sort(new TripRatingComparer());
			trips.Reverse();
		
			List<Trip> highestRatedTrips = new List<Trip>();
			Trip highestRating = trips[0];

			foreach (Trip trip in trips)
			{
				if (trip.Rating == highestRating.Rating)
				{
					highestRatedTrips.Add(trip);
				}
				else
				{
					break;
				}
			}

			return highestRatedTrips;
		}

		public List<Trip> GetMostRecentTrips(List<Trip> trips)
		{
			trips.Sort(new TripTimestampComparer());
			trips.Reverse();

			List<Trip> mostRecentTrips = new List<Trip>();

			int count = Math.Min(3, trips.Count);
			for (int i = 0; i < count; i++)
			{
				mostRecentTrips.Add(trips[i]);
			}

			return mostRecentTrips;
		}


		// The methods below are the older version

		public List<Trip> GetHighestRatedTripsOld(List<Trip> trips)
		{
			List<Trip> highestRatedTrips = new List<Trip>();
			Trip pickedTrip = trips[0];
			foreach (Trip t in trips)
			{
				if (pickedTrip.Rating < t.Rating)
				{
					pickedTrip = t;
				}
			}
			foreach (Trip t in trips)
			{
				if (t.Rating == pickedTrip.Rating)
				{
					highestRatedTrips.Add(t);
				}
			}
			return highestRatedTrips;
		}


		/*public List<Trip> GetThreeRecentHighestRatedTrips(List<Trip> highestRatedTrips)
		{
			bool change = true;
			Trip exchange;

            for (int t = 0; t < highestRatedTrips.Count - 1; t++)
            {
                if (Int64.Parse(highestRatedTrips[t].Timestamp) < Int64.Parse(highestRatedTrips[t + 1].Timestamp))
                {
					change = true;
					exchange = highestRatedTrips[t];
					highestRatedTrips[t] = highestRatedTrips[t + 1];
					highestRatedTrips[t + 1] = exchange;
				}
            }

			if (highestRatedTrips.Count <= 3)
			{
				return highestRatedTrips;
			}
            else
            {
                List<Trip> topThreeRecentTrips = new List<Trip>();
                for (int a = 0; a < 3; a++)
                {
                    topThreeRecentTrips.Add(highestRatedTrips[a]);
                }
                return topThreeRecentTrips;
            }



		}*/

		/*	public Trip GetLowestRatedTrip(List<Trip> trips)
			{
				Trip trip = trips[0];
				for (int i = 1; i < trips.Count; i++)
				{
					if (trip.Rating > trips[i].Rating)
					{
						trip = trips[i];
					}
				}

				return trip;
			}*/

		/*public List<Trip> OrderByRate(List<Trip> trips, string orderType = "Asc")
        {
            bool change = true;
            Trip exchange;

            while (change)
            {
                change = false;
                for (int j = 0; j < trips.Count - 1; j++)
                {
                    if (
                        (trips[j].Rating > trips[j + 1].Rating && orderType == "Asc") ||
                        (trips[j].Rating < trips[j + 1].Rating && orderType == "Desc")
                        )
                    {
                        change = true;
                        exchange = trips[j];
                        trips[j] = trips[j + 1];
                        trips[j + 1] = exchange;
                    }
                }
            }

            return trips;
        }*/

	}
}