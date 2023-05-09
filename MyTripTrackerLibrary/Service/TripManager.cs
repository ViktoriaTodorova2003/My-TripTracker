using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
using MyTripTrackerLibrary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Service
{
	public class TripManager
	{
		IStorageManager databaseManager;
		LandmarkManager landmarkManager;
		List<Trip> trips = new List<Trip>();

		public TripManager(IStorageManager databaseManager, LandmarkManager landmarkManager)
		{
			this.databaseManager = databaseManager;
			this.landmarkManager = landmarkManager;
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
	}
}
