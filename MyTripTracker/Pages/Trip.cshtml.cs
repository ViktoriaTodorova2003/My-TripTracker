using System.Reflection.Metadata;

namespace MyTripTracker.Pages
{
    public class Trip
    {
        public Trip()
        { }

        public Trip(string destination, string hotel, string landmarks, int rating)
        {
            Destination = destination;
            Hotel = hotel;
            Landmarks = landmarks;
            Rating = rating;
        }

        public string Destination { get; set; }
        public string Hotel { get; set; }
        public string Landmarks { get; set; }
        public int Rating { get; set; }

        public string GetInfo()
        {
            return Destination + " " + Hotel;
        }


    }
}
