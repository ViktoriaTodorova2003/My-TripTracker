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
			List<Trip> expected = this.GetTrips();
			List<Trip> highestRatedTrips = tripProcecssor.GetHighestRatedTrips(testData);
            Assert.AreEqual(expected[5].Id, highestRatedTrips[0].Id);
			Assert.AreEqual(expected[5].Rating, highestRatedTrips[0].Rating);
		}

        [TestMethod]
        public void GetMostRecentTopTrips() 
        {
			TripProcessor tripProcecssor = new TripProcessor();
			List<Trip> testData = this.TopTrips();
			List<Trip> expected = this.TopTrips();
			List<Trip> recentTopTrips = tripProcecssor.GetMostRecentTrips(testData);
            Assert.AreEqual(expected[5].Id, recentTopTrips[0].Id);
			Assert.AreEqual(expected[4].Id, recentTopTrips[1].Id);
			Assert.AreEqual(expected[3].Id, recentTopTrips[2].Id);
		}



        protected List<Trip> GetTrips()
        {
            List<Trip> trips = new List<Trip>();
            long timestamp = 1686062815;

			for (int i = 0; i <= 5; i++)
            {
                Trip trip = new Trip();
                trip.Rating = i;
                trip.Id = i;
                trip.Timestamp = timestamp;
                timestamp ++;
                trips.Add(trip);
            }
            return trips;
        }

        public List<Trip> TopTrips()
        {
            List<Trip> topTrips = new List<Trip>();
            foreach (Trip t in GetTrips())
            {
                t.Rating = 5;
                topTrips.Add(t);
            }
            return topTrips;
        }
    }
}