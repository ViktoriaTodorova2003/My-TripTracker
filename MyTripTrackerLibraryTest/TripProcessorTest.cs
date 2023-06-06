using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;
using MyTripTrackerLibrary.Service;
using DatabaseLibrary.Models;
using MyTripTrackerLibraryTest.DataBaseMock.Storage;
using DatabaseLibrary.Interfaces;
using MyTripTrackerLibraryTest.DataBaseMock;

namespace MyTripTrackerLibraryTest
{
    [TestClass]
    public class TripProcessorTest
    {
        [TestMethod]
        public void GetHighestRatedTrips()
        {
			TripProcessor tripProcecssor = new TripProcessor();
            List<Trip> testData = this.GetTrips();
            List<Trip> highestRatedTrips = tripProcecssor.GetHighestRatedTrips(testData);
            Assert.AreEqual(testData[5].Destination, highestRatedTrips[0].Destination);
			Assert.AreEqual(testData[5].Rating, highestRatedTrips[0].Rating);
		}

        protected List<Trip> GetTrips()
        {
            List<Trip> trips = new List<Trip>();
            for (int i = 0; i <= 5; i++)
            {
                Trip trip = new Trip();
                trip.Rating = i;
                trip.Id = i;
                trips.Add(trip);
            }
            return trips;
        }
    }
}