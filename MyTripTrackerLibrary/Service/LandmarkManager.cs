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
            landmarkRepository.CreateLandmark(landmark);
            return landmark;
        }

        public List<Landmark> GetTripLandmarks(int? tripId)
        {
            List<Landmark> tripLandmarks= new List<Landmark>();
            LandmarkRepository landmarkRepository = databaseManager.GetLandmarkRepository();
			Console.WriteLine(tripId);
            tripLandmarks = landmarkRepository.GetBy(tripId);
            return tripLandmarks;
        }
    }
}
