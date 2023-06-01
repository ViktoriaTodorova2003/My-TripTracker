using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;
using MyTripTrackerLibrary.Service;
using DatabaseLibrary.Models;


namespace MyTripTrackerLibraryTest
{
    [TestClass]
    public class TripProcessorTest
    {
        /*[TestMethod]
        public void TestGetHighestRated()
        {

            // System Under Test
            TripProcessor tripProcessor = new TripProcessor();
            Trip trip;

            // Test Data
            List<Trip> trips = this.GetTrips();

            List<Trip> middle = new List<Trip> { trips[0], trips[1], trips[2], trips[5], trips[3], trips[4] };
            List<Trip> first = new List<Trip> { trips[5], trips[1], trips[2], trips[0], trips[3], trips[4] };
            List<Trip> last = new List<Trip> { trips[0], trips[1], trips[2], trips[4], trips[3], trips[5] };

            Assert.AreEqual(trips[5], tripProcessor.GetHighestRatedTrips(middle));
            Assert.AreEqual(trips[5], tripProcessor.GetHighestRatedTrips(first));
            Assert.AreEqual(trips[5], tripProcessor.GetHighestRatedTrips(last));
        }*/

        //[TestMethod]
        public void TestGetLowestRated()
        {

            // System Under Test
            TripProcessor tripProcessor = new TripProcessor();
            Trip trip;

            // Test Data
            List<Trip> trips = this.GetTrips();

            List<Trip> middle = new List<Trip> { trips[0], trips[1], trips[2], trips[5], trips[3], trips[4] };
            List<Trip> first = new List<Trip> { trips[5], trips[1], trips[2], trips[0], trips[3], trips[4] };
            List<Trip> last = new List<Trip> { trips[0], trips[1], trips[2], trips[4], trips[3], trips[5] };

            /*Assert.AreEqual(trips[0], tripProcessor.GetLowestRatedTrip(middle));
            Assert.AreEqual(trips[0], tripProcessor.GetLowestRatedTrip(first));
            Assert.AreEqual(trips[0], tripProcessor.GetLowestRatedTrip(last));*/
        }

        //[TestMethod]
        public void TestOrderByRateAsc()
        {

            // System Under Test
            TripProcessor tripProcessor = new TripProcessor();
            Trip trip;

            // Test Data
            List<Trip> trips = this.GetTrips();

            List<Trip> middle = new List<Trip> { trips[0], trips[1], trips[2], trips[5], trips[3], trips[4] };
            List<Trip> first = new List<Trip> { trips[5], trips[1], trips[2], trips[0], trips[3], trips[4] };
            List<Trip> last = new List<Trip> { trips[0], trips[1], trips[2], trips[4], trips[3], trips[5] };
/*
            CollectionAssert.AreEqual(trips, tripProcessor.OrderByRate(middle));
            CollectionAssert.AreEqual(trips, tripProcessor.OrderByRate(first));
            CollectionAssert.AreEqual(trips, tripProcessor.OrderByRate(last));*/
        }

        //[TestMethod]
        public void TestOrderByRateDesc()
        {

            // System Under Test
            TripProcessor tripProcessor = new TripProcessor();
            Trip trip;

            // Test Data
            List<Trip> trips = this.GetTrips();
            List<Trip> reverse = this.GetTrips();

            List<Trip> middle = new List<Trip> { trips[0], trips[1], trips[2], trips[5], trips[3], trips[4] };
            List<Trip> first = new List<Trip> { trips[5], trips[1], trips[2], trips[0], trips[3], trips[4] };
            List<Trip> last = new List<Trip> { trips[0], trips[1], trips[2], trips[4], trips[3], trips[5] };

            List<Trip> expected = new List<Trip> { trips[5], trips[4], trips[3], trips[2], trips[1], trips[0] };

            /*CollectionAssert.AreEqual(expected, tripProcessor.OrderByRate(first, "Desc"));
            CollectionAssert.AreEqual(expected, tripProcessor.OrderByRate(first, "Desc"));
            CollectionAssert.AreEqual(expected, tripProcessor.OrderByRate(last, "Desc"));*/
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