using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
using MyTripTrackerLibrary.Model;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Service
{
	public class TripManager
	{
		IStorageManager databaseManager;
		LandmarkManager landmarkManager;
		TripProcessor tripProcessor;
		List<Trip> trips = new List<Trip>();

		public TripManager(IStorageManager databaseManager, LandmarkManager landmarkManager, TripProcessor tripProcessor)
		{
			this.databaseManager = databaseManager;
			this.landmarkManager = landmarkManager;
			this.tripProcessor = tripProcessor;
		}

		public Trip AddTrip(string? userId, string destination, string hotel, int rating)
		{
			Trip trip = new Trip(null, destination, hotel, rating);
			TripRepository tripRepository = databaseManager.GetTripRepository();
			Dictionary<string, string> data = new Dictionary<string, string> {
				{"userId", userId },
				{"type", "test" },
				{"destination", destination },
				{"hotel", hotel },
/*				{"landmarks", landmarks},*/
				{"rating", rating.ToString()}
			};
			int? tripId = tripRepository.Create(data);
			trip.Id = tripId;
			return trip;
		}

		public BusinessTrip AddBussinesTrip(string? userId, string destination, string hotel, int rating, string conference)
		{
			BusinessTrip trip = new BusinessTrip(null, destination, hotel, rating, conference);
			TripRepository tripRepository = databaseManager.GetTripRepository();
			Dictionary<string, string> data = new Dictionary<string, string> {
				{"userId", userId },
				{"type", "bussines_trip" },
				{"destination", destination },
				{"hotel", hotel },
				{"rating", rating.ToString()},
				{"conference", conference }
			};
			int? tripId = tripRepository.CreateBussines(data);
			trip.Id = tripId;
			return trip;
		}

		public List<Trip> GetTrips()
		{
			trips.Clear();
			TripRepository tripRepository = databaseManager.GetTripRepository();
			foreach (Dictionary<string, string> tripString in tripRepository.GetAll())
			{
				Trip trip = new Trip(int.Parse(tripString["Id"]), tripString["Destination"], tripString["Hotel"], int.Parse(tripString["Rating"]));
				trip.Landmarks = landmarkManager.GetTripLandmarks(trip.Id);
				trips.Add(trip);
			}
			return trips;
		}

		public void DeleteTrip(int id)
		{
			TripRepository tripRepository = databaseManager.GetTripRepository();
			tripRepository.Delete(id);
		}

/*		public Trip GetTopRatedTrips()
		{
			List<Trip> allTrips = new List<Trip>();
			allTrips = this.GetTrips();

            Trip highestRatedTrip = allTrips[0];
            for (int i = 1; i < allTrips.Count; i++)
            {
                if (highestRatedTrip.Rating < allTrips[i].Rating)
                {
                    highestRatedTrip = allTrips[i];
                }
            }
            return highestRatedTrip;
        }*/

		public List<Trip> GetTopRatedTrips()
		{
            List<Trip> allTrips = new List<Trip>();
            allTrips = this.GetTrips();

			return tripProcessor.GetHighestRatedTrips(allTrips);

        }

		public Trip GetLowestRatedTrip()
		{
            List<Trip> allTrips = new List<Trip>();
            allTrips = this.GetTrips();

            return tripProcessor.GetLowestRatedTrip(allTrips);

        }
    }
}
