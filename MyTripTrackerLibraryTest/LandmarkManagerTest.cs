using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Models;
using MyTripTrackerLibrary.Service;
using MyTripTrackerLibraryTest.DataBaseMock.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibraryTest
{
    [TestClass]
    public class LandmarkManagerTest
    {
        [TestMethod]
        public void GetTripLandmarks()
        {   
            IStorageManager storageManagerMock = new DatabaseManagerMock();
            LandmarkManager landmarkManager = new LandmarkManager(storageManagerMock);
            List<Landmark> list = landmarkManager.GetTripLandmarks(1);

            List<Landmark> expected = new List<Landmark> {
                new Landmark(1, "landmark-1", 1), new Landmark(2, "landmark-2", 1), new Landmark(3, "landmark-3", 1)
            };

            for (int i = 0; i < expected.Count; i++)
            {
                Assert.AreEqual(expected[i].Name, list[i].Name);
                Assert.AreEqual(expected[i].Id, list[i].Id);
                Assert.AreEqual(expected[i].TripId, list[i].TripId);
            }

        }

		[TestMethod]
		public void AddLandmark()
		{
			IStorageManager storageManagerMock = new DatabaseManagerMock();
			LandmarkManager landmarkManager = new LandmarkManager(storageManagerMock);
            string landmarkName = "EiffelTower";
            int tripId = 200;

			Landmark testLandmark = landmarkManager.AddLandmark(landmarkName, tripId);

            Assert.AreEqual(100, testLandmark.Id);
            Assert.AreEqual("EiffelTower", testLandmark.Name );
            Assert.AreEqual(200, testLandmark.TripId);

		}
	}
}
