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
using MyTripTrackerLibrary.Exceptions;
using DatabaseLibrary.Exceptions;
using System.Security.Cryptography.X509Certificates;

namespace MyTripTrackerLibrary.Service
{
	public class TripManager
	{
		public delegate int? PostProcessing(TripRepository tripRepository, int? tripId, int? childId);

		public PostProcessing PostProcessor { get; set; }

		private int? childId = null;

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
			try
			{
				TripRepository tripRepository = databaseManager.GetTripRepository();
				trip.Id = tripRepository.Create(userId, trip);
				//this.PostProcessor?.Invoke(tripRepository, trip.Id, this.childId);
				return trip;
			}
			catch (ItemCreationException exception)
			{
				throw new ObjectCreationFailedException("Trip Creation Failed.");
			}
		}

		// Bussines Trip
		public BusinessTrip AddTrip(string? userId, BusinessTrip trip)
		{
			TripRepository tripRepository = databaseManager.GetTripRepository();
			Trip tripBase = this.AddTrip(userId, (Trip)trip);
			trip.Id = tripBase.Id;
			this.childId = tripRepository.Create(userId, trip);						
			return trip;
		}

		// Private Trip
		public PersonalTrip AddTrip(string? userId, PersonalTrip trip)
		{
			TripRepository tripRepository = databaseManager.GetTripRepository();
			Trip tripBase = this.AddTrip(userId, (Trip)trip);
			trip.Id = tripBase.Id;
			this.childId = tripRepository.Create(userId, trip);			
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

		public List<Trip> GetUserTrips(int userId)
		{
			trips.Clear();
			TripRepository tripRepository = databaseManager.GetTripRepository();
			foreach (Trip trip in tripRepository.GetUserTrips(userId))
			{
				trip.Landmarks = landmarkManager.GetTripLandmarks(trip.Id);
				trips.Add(trip);
			}
			return trips;
		}

		public List<Trip> GetUserTripsNoLandmarks(int userId)
		{
			trips.Clear();
			TripRepository tripRepository = databaseManager.GetTripRepository();
			foreach (Trip trip in tripRepository.GetUserTrips(userId))
			{
				trips.Add(trip);
			}
			return trips;
		}

		public List<BusinessTrip> GetBusinessTrips(int userId)
		{
			List<BusinessTrip> allBusinessTrips = new List<BusinessTrip>();
			TripRepository tripRepository = databaseManager.GetTripRepository();
			foreach (Trip trip in this.GetUserTrips(userId))
			{
				Console.WriteLine(trip.Type);
				if (trip.Type == "bussines_trip")
				{
					BusinessTrip businessTrip = tripRepository.GetBusinessTripBy(trip.Id);
					if (businessTrip == null)
					{
						continue;
					}
					businessTrip.Destination = trip.Destination;
					businessTrip.Hotel = trip.Hotel;	
					businessTrip.Rating = trip.Rating;
					businessTrip.Timestamp= trip.Timestamp;
					allBusinessTrips.Add(businessTrip);
				}
			}

			return allBusinessTrips;
		}

		public List<PersonalTrip> GetPersonalTrips(int userId)
		{
			List<PersonalTrip> allPersonalTrips = new List<PersonalTrip>();
			TripRepository tripRepository = databaseManager.GetTripRepository();
			foreach (Trip trip in GetUserTrips(userId))
			{
				//Console.WriteLine(trip.Type);
				if (trip.Type == "private_trip")
				{
					PersonalTrip personalTrip = tripRepository.GetPersonalTripBy(trip.Id);
					if (personalTrip == null)
					{
						continue;
					}
					personalTrip.Destination = trip.Destination;
					personalTrip.Hotel = trip.Hotel;
					personalTrip.Rating = trip.Rating;
					personalTrip.Timestamp = trip.Timestamp;
					allPersonalTrips.Add(personalTrip);
				}
			}
			return allPersonalTrips;
		}


		public void DeleteTrip(int id)
		{
			TripRepository tripRepository = databaseManager.GetTripRepository();
			tripRepository.Delete(id);
		}

		public List<Trip>? TopThreeRecentTrips(int userId)
		{
			List<Trip> userTrips = this.GetUserTrips(userId);
			if ( userTrips.Count == 0)
			{
				return null;
			}
			List<Trip>? topRatedTrips = tripProcessor.GetHighestRatedTrips(userTrips);
			List<Trip>? topThreeRecentTrips = tripProcessor.GetMostRecentTrips(topRatedTrips);
			return topThreeRecentTrips;
		}

/*		public List<Trip> GetTopRatedTrips()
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

		}*/
	}
}
