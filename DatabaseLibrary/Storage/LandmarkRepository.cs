using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Models;

namespace DatabaseLibrary.Storage
{
	public class LandmarkRepository : AbsractRepository, ILandmarkRepository
	{

		public int? CreateLandmark(Landmark landmark)
		{
			Dictionary<string, string> data = new Dictionary<string, string> {
				{"name", landmark.Name },
				{"tripId", landmark.TripId.ToString() }
			};
			string sql = "INSERT INTO [Landmark] (Name, TripId) OUTPUT INSERTED.ID VALUES (@name, @tripId)";
			return this.processCreate(sql, data);
		}

		public List<Landmark> GetBy(int? tripId)
		{
			List<string> columns = new List<string> { "Id", "Name", "TripId" };
			return this.processGetByTripId(columns, "Landmark", tripId );
		}

		protected List<Landmark> processGetByTripId(List<string> columns, string tableName, int? where)
		{
			Dictionary<string, string> info;
			var conn = DBconnection.GetConnection();
			string sql = this.CreateSelectQuery(columns, tableName, false, null);
			char[] charsToTrim = { ';' };
			sql = sql.Trim(charsToTrim);
			sql += $"WHERE Landmark.TripId = {where};";
			SqlCommand cmd = new SqlCommand(sql, conn);
			conn.Open();
			SqlDataReader dr = cmd.ExecuteReader();
			List<Landmark> landmarksById = new List<Landmark>();
			while (dr.Read())
			{
				int i = 0;
				Landmark landmark = new Landmark();
				landmark.Id = (int)dr[0];
				landmark.Name = (string)dr[1];
				landmark.TripId= (int)dr[2];
				landmarksById.Add(landmark);
			}
			conn.Close();
			return landmarksById;
		}

		public int? CreateLandmark(IDictionary<string, string> data)
		{
			throw new NotImplementedException();
		}

		public override void Delete(int? id)
		{
			throw new NotImplementedException();
		}

		/*public override List<Dictionary<string, string>> GetAll()
		{
			throw new NotImplementedException();
		}*/

		/*public override void Update(IDictionary<string, string> data)
		{
			throw new NotImplementedException();
		}*/
	}
}
