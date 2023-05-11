//using MyTripTrackerLibrary.Model;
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
			string sql = "INSERT INTO [Trip] (UserId, Destination, Type, Hotel, Rating) OUTPUT INSERTED.ID VALUES (@userId, @destination, @type, @hotel, @rating)";
			return this.processCreate(sql, data);
		}
		public int? CreateBussines(IDictionary<string, string> data)
		{
			string sql = "INSERT INTO [Trip] (UserId, Destination, Type, Hotel, Rating, Conference) OUTPUT INSERTED.ID VALUES (@userId, @destination, @type, @hotel, @rating, @Conference)";
			return this.processCreate(sql, data);
		}

		public int? CreateLandmark(IDictionary<string, string> data)
		{
            string sql = "INSERT INTO [Landmark] (Name, TripId) OUTPUT INSERTED.ID VALUES (@name, @tripId)";
            return this.processCreate(sql, data);
        }

		public override List<Dictionary<string, string>> GetAll()
		{
			List<string> columns = new List<string> { "Id", "Destination", "Hotel", "Rating" };
			return this.processList(columns, "Trip");
		}


		public override void Delete(int? id)
		{
			this.processDelete(id, "Trip");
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
