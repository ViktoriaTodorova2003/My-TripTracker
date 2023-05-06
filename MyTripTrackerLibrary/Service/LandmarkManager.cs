using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Storage;
using MyTripTrackerLibrary.Model;
using DatabaseLibrary.Interfaces;

namespace MyTripTrackerLibrary.Service
{
    public class LandmarkManager
    {
        IStorageManager databaseManager;

        public LandmarkManager(IStorageManager databaseManager)
        {
            this.databaseManager = databaseManager;
        }

        public Landmark AddLandmark(string name, int tripId)
        {
            Landmark landmark = new Landmark(null, name, tripId);
            TripRepository tripRepository = databaseManager.GetTripRepository();
            Dictionary<string, string> data = new Dictionary<string, string> {
                {"name", name },
                {"tripId", tripId.ToString() }
            };
            tripRepository.CreateLandmark(data);
            return landmark;
        }
    }
}
