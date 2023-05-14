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

		public override int? Create(IDictionary<string, string> data)
		{
			string sql = "INSERT INTO [Trip] (UserId, Destination, Type, Hotel, Rating, Timestamp) OUTPUT INSERTED.ID VALUES (@userId, @destination, @type, @hotel, @rating, @timestamp)";
			return this.processCreate(sql, data);
		}

		public int? CreateLandmark(IDictionary<string, string> data)
		{
			string sql = "INSERT INTO [Landmark] (Name, TripId) OUTPUT INSERTED.ID VALUES (@name, @tripId)";
			return this.processCreate(sql, data);
		}

		public override List<Dictionary<string, string>> GetAll()
		{
			List<string> columns = new List<string> { "Id", "Destination", "Hotel", "Rating", "Timestamp" };
			return this.processList(columns, "Trip");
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

		public override void Update(IDictionary<string, string> data)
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