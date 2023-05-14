using System.Reflection.Metadata;
using System.ComponentModel.DataAnnotations;

namespace MyTripTrackerLibrary.Model
{
    public class Trip
    {
        public Trip()
        { }

        public Trip(int? id, string destination, string hotel, int rating, string timestamp)
        {
			this.Id = id;
			Destination = destination;
            Hotel = hotel;
            Rating = rating;
            Timestamp = timestamp;
        }


        public int? Id { get; set; }
		[Required]
        public string Destination { get; set; }
        [Required]
        public string Hotel { get; set; }
        [Required]
        public List<Landmark> Landmarks { get; set; }
        [Required]
        public int Rating { get; set; }
		public string Type { get; set; }
        public string Timestamp = GetTimestamp(DateTime.Now);

		public static String GetTimestamp(DateTime value)
		{
			return value.ToString("yyyyMMddHHmmssffff");
		}
		//  ...later on in the code
		String timeStamp = GetTimestamp(DateTime.Now);
		

		public string GetInfo()
        {
            return Destination + " " + Hotel;
        }


    }
}
