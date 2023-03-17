using System.Reflection.Metadata;
using System.ComponentModel.DataAnnotations;

namespace MyTripTrackerLibrary.Model
{
    /*MyTripTracker.Pages*/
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

        [Required]
        public string Destination { get; set; }
        [Required]
        public string Hotel { get; set; }
        [Required]
        public string Landmarks { get; set; }
        [Required]
        public int Rating { get; set; }

        public string GetInfo()
        {
            return Destination + " " + Hotel;
        }


    }
}
