//using MyTripTrackerLibrary.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Storage
{
	public class TripRepository
	{
		public void CreateTrip(string destination, string hotel, string landmarks, int rating)
		{
			var conn = DBconnection.GetConnection();
			string sql = "INSERT INTO [Trip] (UserId, Destination, Type, Hotel, Lamdmarks, Rating) VALUES (@userId, @destination, @type, @hotel, @landmarks, @rating)";
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@UserId", "100");
			cmd.Parameters.AddWithValue("@Destination", destination);
			cmd.Parameters.AddWithValue("@Type", "Personal");
			cmd.Parameters.AddWithValue("@Hotel", hotel);
			cmd.Parameters.AddWithValue("@Landmarks", landmarks);
			cmd.Parameters.AddWithValue("@Rating", rating);
			conn.Open();
			int effectedRows = cmd.ExecuteNonQuery();
			conn.Close();
		}

		public List<Dictionary<string, string>> GetTrips()
		{
			Dictionary<string, string> trip;
			var conn = DBconnection.GetConnection();
			string sql = "SELECT Id, Desination, Hotel, Landmarks, Rating FROM [Trip];";
			SqlCommand cmd = new SqlCommand(sql, conn);
			conn.Open();
			SqlDataReader dr = cmd.ExecuteReader();
			List<Dictionary<string, string>> allTripsString = new List<Dictionary<string, string>>();
			while (dr.Read())
			{
				trip = new Dictionary<string, string>();
				//var user = new User(dr[1].ToString(), dr[2].ToString(), dr[3].ToString());
				//user.Id = (int)dr[0];
				trip["id"] = dr[0].ToString();
				trip["destination"] = dr[1].ToString();
				trip["hotel"] = dr[2].ToString();
				trip["landmarks"] = dr[3].ToString();
				trip["rating"] = dr[4].ToString();

				allTripsString.Add(trip);
			}
			conn.Close();
			return allTripsString;
		}

		/*		public List<Trip> GetAllTrips()
				{
					var conn = DBconnection.GetConnection();
					List<Trip> allTrips = new List<Trip>();
					//SqlConnection conn = new SqlConnection(DatabaseConnection);
					string sql = "SELECT Id, UserId, Destination, Type, Hotel, Landmarks, Rating FROM Trip";
					SqlCommand cmd = new SqlCommand(sql, conn);

					conn.Open();
					Object result = cmd.ExecuteScalar();
					SqlDataReader dr = cmd.ExecuteReader();
					while (dr.Read())
					{
						Console.WriteLine(dr["Id"].ToString());
						Console.WriteLine(dr["Destination"].ToString());
						Console.WriteLine(dr["Rating"].ToString());

						var trip = new Trip(dr["Destination"].ToString(), dr["Hotel"].ToString(), dr["Landmarks"].ToString(), 0*//*(int)dr["Rating"]*//*);
						allTrips.Add(trip);
					}
					conn.Close();
					return allTrips;
				}*/
	}
}
