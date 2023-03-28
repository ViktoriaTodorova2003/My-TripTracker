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
			tripRepository.CreateTrip(destination, hotel, landmarks, rating);
			return trip;
		}
		public List<Trip> GetTrips()
		{
			trips.Clear();
			TripRepository tripRepository = databaseManager.GetTripRepository();
			foreach (Dictionary<string, string> tripString in tripRepository.GetTrips())
			{
				Trip trip = new Trip(int.Parse(tripString["id"]), tripString["destination"], tripString["hotel"], tripString["landmarks"], int.Parse(tripString["id"]));
				trips.Add(trip);
			}
			return trips;
		}
	}
}
