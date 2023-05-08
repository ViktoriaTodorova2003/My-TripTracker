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
		List<Trip> trips = new List<Trip>();

		public TripManager(IStorageManager databaseManager)
		{
			this.databaseManager = databaseManager;
		}

		public Trip AddTrip(string destination, string hotel, string landmarks, int rating)
		{
			Trip trip = new Trip(null, destination, hotel, landmarks, rating);
			TripRepository tripRepository = databaseManager.GetTripRepository();
			Dictionary<string, string> data = new Dictionary<string, string> {
				{"userId", "100" },
				{"type", "test" },
				{"destination", destination },
				{"hotel", hotel },
				{"landmarks", landmarks},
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
				Trip trip = new Trip(int.Parse(tripString["Id"]), tripString["Destination"], tripString["Hotel"], tripString["Landmarks"], int.Parse(tripString["Rating"]));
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
