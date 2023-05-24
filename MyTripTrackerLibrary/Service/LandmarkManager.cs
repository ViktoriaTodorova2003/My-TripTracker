using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Storage;
using MyTripTrackerLibrary.Model;
using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Models;

namespace MyTripTrackerLibrary.Service
{
    public class LandmarkManager
    {
        IStorageManager databaseManager;

        public LandmarkManager()
        { }

        public LandmarkManager(IStorageManager databaseManager)
        {
            this.databaseManager = databaseManager;
        }

        public Landmark AddLandmark(string name, int tripId)
        {
            Landmark landmark = new Landmark(0, name, tripId);
            LandmarkRepository landmarkRepository = databaseManager.GetLandmarkRepository();
            Dictionary<string, string> data = new Dictionary<string, string> {
                {"name", name },
                {"tripId", tripId.ToString() }
            };
            landmarkRepository.CreateLandmark(data);
            return landmark;
        }

        public List<Landmark> GetTripLandmarks(int? tripId)
        {
            List<Landmark> tripLandmarks= new List<Landmark>();
            LandmarkRepository landmarkRepository = databaseManager.GetLandmarkRepository();
			Console.WriteLine(tripId);
            tripLandmarks = landmarkRepository.GetBy(tripId);
			/*foreach (Dictionary<string, string> landmark in landmarkRepository.GetBy(tripId))
            {
                Landmark newLandmark = new Landmark(int.Parse(landmark["Id"]), landmark["Name"], int.Parse(landmark["TripId"]));
                tripLandmarks.Add(newLandmark);
				
				Console.WriteLine(newLandmark.Name);
            }*/
            return tripLandmarks;
        }
    }
}
