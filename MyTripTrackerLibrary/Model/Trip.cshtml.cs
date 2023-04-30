using System.Reflection.Metadata;
using System.ComponentModel.DataAnnotations;

namespace MyTripTrackerLibrary.Model
{
    public class Trip
    {
        public Trip()
        { }

        public Trip(int? id, string destination, string hotel, string landmarks, int rating)
        {
			this.Id = id;
			Destination = destination;
            Hotel = hotel;
            Landmarks = landmarks;
            Rating = rating;
        }

/*        public Trip(int? id, string destination, string hotel, int rating)
        {
            this.Id = id;
            Destination = destination;
            Hotel = hotel;
            Rating = rating;
        }*/

        public int? Id { get; set; }
		[Required]
        public string Destination { get; set; }
        [Required]
        public string Hotel { get; set; }
        [Required]
        public string Landmarks { get; set; } = "aa";
        [Required]
        public int Rating { get; set; }

        public string GetInfo()
        {
            return Destination + " " + Hotel;
        }


    }
}
