using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Storage;
//using MyTripTrackerLibrary.Model;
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
			ILandmarkRepository landmarkRepository = databaseManager.GetLandmarkRepository();          
            int? id = landmarkRepository.CreateLandmark(landmark);
            landmark.Id = (int)id;
            return landmark;
        }

        public List<Landmark> GetTripLandmarks(int? tripId)
        {
            List<Landmark> tripLandmarks= new List<Landmark>();
            ILandmarkRepository landmarkRepository = databaseManager.GetLandmarkRepository();
            tripLandmarks = landmarkRepository.GetBy(tripId);
            return tripLandmarks;
        }
    }
}
