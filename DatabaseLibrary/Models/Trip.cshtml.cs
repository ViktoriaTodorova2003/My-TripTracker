using System.Reflection.Metadata;
using System.ComponentModel.DataAnnotations;
using DatabaseLibrary.Models;

namespace DatabaseLibrary.Models
{
    public class Trip
    {
        private int? id;
        private string destination;
        private string hotel;
		private string type;
        private int rating;
        private int userId;
        private int? conferenceId;
        /*private int? businessTripId;
		private int? personalTripId;*/

		public Trip()
        { }

        public Trip(int? id, string destination, string type, string hotel, int rating, long timestamp)
        {
			this.Id = id;
			Destination = destination;
			this.Type = type;
            Hotel = hotel;
            Rating = rating;
            Timestamp = timestamp;
        }

		public int? Id 
        { 
            get { return id; }
            set { id = value; } 
        }

		[Required]
		public string Destination 
        {
            get { return destination; }
            set { destination = value.Length > 50 ? value[..50] : value; } 
        }

		[Required]
		public string Hotel 
        {
            get { return hotel; }
            set { hotel = value.Length > 50 ? value[..50] : value; }
        }

		public string Type
		{
			get { return type; }
			set { type = value; }
		}

		[Required]
		public int Rating 
        {
            get { return rating; }
            set { rating = value; }
            // check value
        }

		public int UserId
		{
			get { return userId; }
			set { userId = value; }
		}

/*        public int? ConfrenceId
		{
            get { return conferenceId; }
            set { conferenceId = value; }
        }*/

		/*public int? BusinessTripId
		{
			get { return businessTripId; }
			set { businessTripId = value; }
		}

		public int? PersonalTripId
		{
			get { return personalTripId; }
			set { personalTripId = value; }
		}*/

		//[Required]
		public List<Landmark>? Landmarks { get; set; }
		//public string Type { get; set; }
		public long Timestamp = GetTimestamp(DateTime.Now);


		public static long GetTimestamp(DateTime value)
		{
			long Timestamp = new DateTimeOffset(value).ToUnixTimeSeconds();
			return Timestamp;
		}

		/*public static String GetTimestamp(DateTime value)
		{
			return value.ToString("yyyyMMddHHmmssffff");
		}
		//  ...later on in the code
		String timeStamp = GetTimestamp(DateTime.Now);*/


		public string GetInfo()
        {
            return Destination + " " + Hotel;
        }


    }
}
