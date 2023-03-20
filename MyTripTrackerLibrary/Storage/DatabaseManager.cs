using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using MyTripTrackerLibrary.Model;

namespace MyTripTrackerLibrary.Storage
{
	public class DatabaseManager
	{
		const string DatabaseConnection = "server=mssqlstud.fhict.local;database=dbi500564_i500564vt;uid=dbi500564_i500564vt;password=Jck8skU3Xw;";

		public void AddTrip( )
		{

		}

		public List<Trip> GetAllTrips()
		{
			List<Trip> allTrips = new List<Trip>();
			SqlConnection conn = new SqlConnection(DatabaseConnection);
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
			}
			conn.Close();
			return allTrips;
		}

	}
}
