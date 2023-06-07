using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Models;
//using MyTripTrackerLibrary.Model;


namespace DatabaseLibrary.Storage
{
	public class UserRepository : AbsractRepository, IUserRepository
	{
		public int? Create(User user)
		{
			Dictionary<string, string> data = new Dictionary<string, string>{
				{"name", user.Name },
				{"email", user.Email},
				{"password", BCrypt.Net.BCrypt.HashPassword(user.Password) }};
			string sql = "INSERT INTO [User] (Name, Email, Password) OUTPUT INSERTED.ID VALUES (@name, @email, @password)";
			return this.processCreate(sql, data);
		}

		public override void Delete(int? id)
		{
			TripRepository tripRepository = new TripRepository();

			foreach (Trip t in this.GetTripsByUserId(id))
			{
				tripRepository.Delete(t.Id);
			}
			this.processDelete(id, "User");

		}

		public List<Trip> GetTripsByUserId(int? userId)
		{
			var conn = DBconnection.GetConnection();
			string sql = "SELECT * FROM Trip WHERE UserId = @userId";
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@userId", userId);

			conn.Open();
			SqlDataReader dr = cmd.ExecuteReader();
			List<Trip> userTrips = new List<Trip>();
			while (dr.Read())
			{
				Trip trip = new Trip();
				trip.Id = (int)dr[0];
				trip.UserId = (int)dr[1];
				trip.Destination = (string)dr[2];
				trip.Type = (string)dr[3];
				trip.Hotel = (string)dr[4];
				trip.Rating = (byte)dr[5];
				trip.Timestamp = Convert.ToInt64(dr[6]);

				userTrips.Add(trip);
			}
			conn.Close();
			return userTrips;
		}

		public void Update(User user)
		{
			Dictionary<string, string> data = new Dictionary<string, string>{
				{"userId", user.Id.ToString()},
				{"name", user.Name },
				{"password", user.Password }};

			string sql = "";
			data["password"].ToString();
			if (data["password"].ToString() == "")
			{
				sql = "UPDATE [User] SET Name = @name WHERE Id = @userId ;";
			}
			else
			{
				data["password"] = BCrypt.Net.BCrypt.HashPassword(data["password"].ToString());
				sql = "UPDATE [User] SET Name = @name, Password = @password WHERE Id = @userId;";
			}
			this.processUpdate(sql, data);
		}

		public List<User> GetAll()
		{
			List<User> users= new List<User>();
			List<string> columns = new List<string> { "Id", "Name", "Email", "Password" };
			foreach (Dictionary<string, string> userString in this.processList(columns, "User", false, null))
			{
				User user = new User(int.Parse(userString["Id"]), userString["Name"], userString["Email"], userString["Password"]);
				users.Add(user);
			}
			return users;
		}

		public User? Get(string email) 
		{
			List<string> columns = new List<string> { "Id", "Name", "Email", "Password" };
			Dictionary<string, string>? userDict = this.processGet("Email", email, columns, "User");
			if (userDict == null) 
			{
				return null;
			}
			return new User(int.Parse(userDict["Id"]), userDict["Name"], userDict["Email"], userDict["Password"]);

		}

	}
}
