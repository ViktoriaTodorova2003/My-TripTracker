using MyTripTrackerLibrary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Service
{
    public class TripProcessor
    {
		public List<Trip> GetHighestRatedTrips(List<Trip> trips)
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


		/*public List<Trip> GetHighestRatedTrips(List<Trip> trips)
        {
            List<Trip> highestRatedTrips= new List<Trip>();
            Trip trip = trips[0];
            for (int i = 1; i < trips.Count; i++)
            {
                if (trip.Rating < trips[i].Rating)
                {
                    trip = trips[i];
                }
            }

            return trip;
        }*/

		public Trip GetLowestRatedTrip(List<Trip> trips)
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
        }

        public List<Trip> OrderByRate(List<Trip> trips, string orderType = "Asc")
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
        }

    }
}