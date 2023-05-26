using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
//using MyTripTrackerLibrary.Model;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Models;

namespace MyTripTrackerLibrary.Service
{
	public class TripManager
	{
		public delegate int? PostProcessing(Conference conference, int? tripId);

		public PostProcessing StartPostProcessing { get; set; }

		public Conference Conference { get; set; }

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

		public Trip AddTrip(string? userId, Trip trip)
		{
			TripRepository tripRepository = databaseManager.GetTripRepository();
			trip.Id = tripRepository.Create(userId, trip);
			this.StartPostProcessing?.Invoke(this.Conference, trip.Id);
			return trip;
		}

		public List<Trip> GetTrips()
		{
			trips.Clear();
			TripRepository tripRepository = databaseManager.GetTripRepository();
			foreach (Trip trip in tripRepository.GetAll())
			{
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

		public List<Trip> GetTopRatedTrips()
		{
			List<Trip> allTrips = new List<Trip>();
			allTrips = this.GetTrips();

			return tripProcessor.GetThreeRecentHighestRatedTrips(allTrips);

		}

		public Trip GetLowestRatedTrip()
		{
			List<Trip> allTrips = new List<Trip>();
			allTrips = this.GetTrips();

			return tripProcessor.GetLowestRatedTrip(allTrips);

		}
		public void UpdateTripConference(int? tripId, int? confId)
		{
			TripRepository tripRepository = databaseManager.GetTripRepository();
			tripRepository.UpdateConferenceId(tripId, confId);
		}
	}
}
