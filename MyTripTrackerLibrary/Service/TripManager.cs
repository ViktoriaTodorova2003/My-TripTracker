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
			Dictionary<string, string> data = new Dictionary<string, string> {
				{"userId", userId },
				{"type", "personal_trip" },
				{"destination", trip.Destination },
				{"hotel", trip.Hotel },
				{"rating", trip.Rating.ToString()}
			};

			trip.Id = tripRepository.Create(data);
			this.StartPostProcessing?.Invoke(this.Conference, trip.Id);

			return trip;
			/*TripRepository tripRepository = databaseManager.GetTripRepository();
			Dictionary<string, string> data = new Dictionary<string, string> {
				{"userId", userId },
				{"type", "personal_trip" },
				{"destination", trip.Destination },
				{"hotel", trip.Hotel },
				{"rating", trip.Rating.ToString()}
			};
			int? tripId = tripRepository.Create(data);
			trip.Id = tripId;
			if (this.StartPostProcessing != null)
			{
				int? confId = this.StartPostProcessing?.Invoke(this.Conference);
				tripRepository.UpdateConferenceId(tripId, confId);
			}
			return trip;*/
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

		/*		public Trip GetTopRatedTrip()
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
		public void UpdateTripConference(int? tripId, int? confId)
		{
			TripRepository tripRepository = databaseManager.GetTripRepository();
			tripRepository.UpdateConferenceId(tripId, confId);
		}
	}
}
