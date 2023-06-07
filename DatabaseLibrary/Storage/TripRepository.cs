using DatabaseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Storage
{
	public class TripRepository : AbsractRepository
	{
		LandmarkRepository landmarkRepository = new LandmarkRepository();

		public int? Create(string? userId, Trip trip)
		{
			string sql = "INSERT INTO [Trip] (UserId, Destination, Type, Hotel, Rating, Timestamp)" +
						"OUTPUT INSERTED.ID " +
						"VALUES (@userId, @destination, @type, @hotel, @rating, @timestamp)";

			Dictionary<string, string> data = new Dictionary<string, string> {
				{"userId", userId },
				{"type", trip.Type },
				{"destination", trip.Destination },
				{"hotel", trip.Hotel },
				{"rating", trip.Rating.ToString()},
				{"timestamp", trip.Timestamp.ToString() }
			};
			return this.processCreate(sql, data);
		}

		public int? Create(string? userId, BusinessTrip trip)
		{
			Console.WriteLine("Bussiness Trip: Create");
			Console.WriteLine("createBussinesTrip");

			string sql = "INSERT INTO [BusinessTrip] (Id, ConferenceName, ConferenceVenue, ConferenceTopic) " +
						 "OUTPUT INSERTED.ID " +
						 "VALUES (@id, @conferenceName, @conferenceVenue, @conferenceTopic)";
			Dictionary<string, string> data = new Dictionary<string, string> {
				{"id", trip.Id.ToString() },
				{"conferenceName", trip.ConferenceName },
                {"conferenceVenue", trip.ConferenceVenue },
                {"conferenceTopic", trip.ConferenceTopic },
            };
			return this.processCreate(sql, data);
		}



		public int? Create(string? userId, PersonalTrip trip)
		{
			string sql = "INSERT INTO [PersonalTrip] (Id, TripBudget, People) " +
						 "OUTPUT INSERTED.ID " +
						 "VALUES (@Id, @tripBudget, @people)";
			Dictionary<string, string> data = new Dictionary<string, string> {
				{"Id", trip.Id.ToString() },
				{"tripBudget", trip.TripBudget.ToString() },
				{"people", trip.People }
			};
			return this.processCreate(sql, data);
		}


		// Refactoring End


		public List<Trip> GetAll()
		{
			List<string> columns = new List<string> { "Id", "Destination", "Type", "Hotel", "Rating", "Timestamp" };
			List<Trip> tripsNoLandmarks = new List<Trip>();
			foreach (Dictionary<string, string> tripString in this.processList(columns, "Trip", false, null))
			{
				Trip trip = new Trip(int.Parse(tripString["Id"]), tripString["Destination"], tripString["Type"], tripString["Hotel"], int.Parse(tripString["Rating"]), long.Parse(tripString["Timestamp"]));
				tripsNoLandmarks.Add(trip);
			}
			return tripsNoLandmarks; 
		}

		public List<Trip> GetUserTrips(int userId)
		{
			List<string> columns = new List<string> { "Id", "Destination", "Type", "Hotel", "Rating", "Timestamp" };
			List<Trip> tripsNoLandmarks = new List<Trip>();
			foreach (Dictionary<string, string> tripString in this.processList(columns, "Trip", true, userId))
			{
				Trip trip = new Trip(int.Parse(tripString["Id"]), tripString["Destination"], tripString["Type"], tripString["Hotel"], int.Parse(tripString["Rating"]), long.Parse(tripString["Timestamp"]));
				tripsNoLandmarks.Add(trip);
			}
			return tripsNoLandmarks;
		}


		public BusinessTrip GetBusinessTripBy(int? tripId)
		{
			List<string> columns = new List<string> { "Id", "ConferenceName", "ConferenceVenue", "ConferenceVenue" };
			return this.processGetBusinessTripById(columns, "BusinessTrip", tripId);
		}

		public PersonalTrip GetPersonalTripBy(int? tripId)
		{
			List<string> columns = new List<string> { "Id", "TripBudget", "People" };
			return this.processGetPersonalTripById(columns, "PersonalTrip", tripId);
		}

		public PersonalTrip processGetPersonalTripById(List<string> columns, string tableName, int? where)
		{
			Dictionary<string, string> info;
			var conn = DBconnection.GetConnection();
			//check
			string sql = this.CreateSelectQuery(columns, tableName, false, null);
			char[] charsToTrim = { ';' };
			sql = sql.Trim(charsToTrim);
			sql += $"WHERE PersonalTrip.Id = {where};";
			//to here
			SqlCommand cmd = new SqlCommand(sql, conn);
			conn.Open();
			SqlDataReader dr = cmd.ExecuteReader();
			if (dr.Read())
			{
				PersonalTrip personalTrip = new PersonalTrip();
				personalTrip.Id = (int)dr[0];
				personalTrip.TripBudget = (int)dr[1];
				personalTrip.People = (string)dr[2];				
				conn.Close();
				return personalTrip;
			}
			conn.Close();
			return null;

		}

		public BusinessTrip processGetBusinessTripById(List<string> columns, string tableName, int? where)
		{
			Dictionary<string, string> info;
			var conn = DBconnection.GetConnection();
			//check
			string sql = this.CreateSelectQuery(columns, tableName, false, null);
			char[] charsToTrim = { ';' };
			sql = sql.Trim(charsToTrim);
			sql += $"WHERE BusinessTrip.Id = {where};";
			//to here
			SqlCommand cmd = new SqlCommand(sql, conn);
			conn.Open();
			SqlDataReader dr = cmd.ExecuteReader();
			if (dr.Read())
			{
				BusinessTrip businessTrip = new BusinessTrip();
				businessTrip.Id = (int)dr[0];
				businessTrip.ConferenceName = (string)dr[1];
				businessTrip.ConferenceTopic = (string)dr[2];
				businessTrip.ConferenceVenue = (string)dr[3];
				conn.Close();
				return businessTrip;
			}
			conn.Close();
			return null;

		}


		public override void Delete(int? id)
		{

			Trip thisTrip = this.GetBy(id);
			this.DeleteLandmarksByTripId(id);
			this.processDelete(id, "Trip");
			if (thisTrip.Type == "bussines_trip" && thisTrip.Id != null)
			{
				this.processDelete(thisTrip.Id, "BusinessTrip");
			}
			else if (thisTrip.Type == "private_trip" && thisTrip.Id != null)
			{
				this.processDelete(thisTrip.Id, "PersonalTrip");
			}
			//Add for personal trip

		}

		public void DeleteLandmarksByTripId(int? tripId)
		{
			string sql = "DELETE FROM Landmark WHERE TripId = @tripId";
			var conn = DBconnection.GetConnection();
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@tripId", tripId);
			conn.Open();
			int effectedRows = cmd.ExecuteNonQuery();
			conn.Close();
		}

		public void UpdateBusinessTripId(int? tripId, int? businessTripId)
		{
			string sql = "UPDATE [Trip] SET BusinessTripId = @BusinessTripId WHERE Id = @Id;";
			Dictionary<string, string> data = new Dictionary<string, string>();
			data["BusinessTripId"] = businessTripId.ToString();
			data["Id"] = tripId.ToString();
			this.processUpdate(sql, data);
		}

		public void UpdatePersonalTripId(int? tripId, int? personalTripId)
		{
			string sql = "UPDATE [Trip] SET PersonalTripId = @PersonalTripId WHERE Id = @Id;";
			Dictionary<string, string> data = new Dictionary<string, string>();
			data["PersonalTripId"] = personalTripId.ToString();
			data["Id"] = tripId.ToString();
			this.processUpdate(sql, data);
		}

		public Trip GetBy(int? tripId)
		{
			List<string> columns = new List<string> { "Id", "UserId", "Destination", "Type", "Hotel", "Rating", "Timestamp" };
			return this.processGetTripById(columns, "Trip", tripId);
		}

		protected Trip processGetTripById(List<string> columns, string tableName, int? where)
		{
			Dictionary<string, string> info;
			var conn = DBconnection.GetConnection();
			string sql = this.CreateSelectQuery(columns, tableName, false, null);
			char[] charsToTrim = { ';' };
			sql = sql.Trim(charsToTrim);
			sql += $"WHERE Trip.Id = {where};";
			SqlCommand cmd = new SqlCommand(sql, conn);
			conn.Open();
			SqlDataReader dr = cmd.ExecuteReader();
			if (dr.Read())
			{
				Trip trip = new Trip();
				trip.Id = (int)dr[0];
				trip.UserId = (int)dr[1];
				trip.Destination = (string)dr[2];
				trip.Type = (string)dr[3];
				trip.Hotel = (string)dr[4];
				trip.Rating = (byte)dr[5];
				//trip.ConfrenceId = Convert.IsDBNull(dr[6]) ? null : (int?)dr[6];
				// (condition) ? result if true : result if false
				trip.Timestamp = Convert.ToInt64(dr[6]);
/*				trip.BusinessTripId = Convert.IsDBNull(dr[8]) ? null : (int?)dr[8];
				trip.PersonalTripId = Convert.IsDBNull(dr[9]) ? null : (int?)dr[9];*/
				conn.Close();
				return trip;
			}
			return null;
		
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