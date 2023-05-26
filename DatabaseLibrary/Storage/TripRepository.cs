using DatabaseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Storage
{
	public class TripRepository : AbsractRepository
	{

		public int? Create(string? userId, Trip trip)
		{
			string sql = "INSERT INTO [Trip] (UserId, Destination, Type, Hotel, Rating, Timestamp) OUTPUT INSERTED.ID VALUES (@userId, @destination, @type, @hotel, @rating, @timestamp)";
			Dictionary<string, string> data = new Dictionary<string, string> {
				{"userId", userId },
				{"type", "personal_trip" },
				{"destination", trip.Destination },
				{"hotel", trip.Hotel },
				{"rating", trip.Rating.ToString()},
				{"timestamp", trip.Timestamp }
			};
			return this.processCreate(sql, data);
		}

		

		public List<Trip> GetAll()
		{
			List<string> columns = new List<string> { "Id", "Destination", "Hotel", "Rating", "Timestamp" };
			List<Trip> tripsNoLandmarks = new List<Trip>();
			foreach (Dictionary<string, string> tripString in this.processList(columns, "Trip"))
			{
				Trip trip = new Trip(int.Parse(tripString["Id"]), tripString["Destination"], tripString["Hotel"], int.Parse(tripString["Rating"]), tripString["Timestamp"]);
				tripsNoLandmarks.Add(trip);
			}
			return tripsNoLandmarks; ;
		}


		public override void Delete(int? id)
		{
			this.processDelete(id, "Trip");
		}

		public void UpdateConferenceId(int? tripId, int? confId)
		{
			string sql = "UPDATE [Trip] SET ConferenceId = @ConferenceId WHERE Id = @Id;";
			Dictionary<string, string> data = new Dictionary<string, string>();
			data["ConferenceId"] = confId.ToString();
			data["Id"] = tripId.ToString();
			this.processUpdate(sql, data);
		}

		public void Update(IDictionary<string, string> data)
		{

			/*			string sql = "";
						data["password"].ToString();
						if (data["password"].ToString() == "")
						{
							sql = "UPDATE [User] SET Name = @name WHERE Id = @userId;";
						}
						else
						{
							data["password"] = BCrypt.Net.BCrypt.HashPassword(data["password"].ToString());
							sql = "UPDATE [User] SET Name = @name, Password = @password WHERE Id = @userId;";
						}
						this.processCreate(sql, data);*/
		}
	}
}