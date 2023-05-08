using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Storage
{
	public class LandmarkRepository : AbsractRepository
	{

		public List<Dictionary<string, string>> GetBy(int? tripId)
		{
			List<string> columns = new List<string> { "Id", "Name", "TripId" };
			return this.processGetByTripId(columns, "Landmark", tripId );
		}

		protected List<Dictionary<string, string>> processGetByTripId(List<string> columns, string tableName, int? where)
		{
			Dictionary<string, string> info;
			var conn = DBconnection.GetConnection();
			string sql = this.CreateSelectQuery(columns, tableName);
			char[] charsToTrim = { ';' };
			sql = sql.Trim(charsToTrim);
			sql += $"WHERE Landmark.TripId = {where};";
			SqlCommand cmd = new SqlCommand(sql, conn);
			conn.Open();
			SqlDataReader dr = cmd.ExecuteReader();
			List<Dictionary<string, string>> entireInfo = new List<Dictionary<string, string>>();
			while (dr.Read())
			{
				int i = 0;
				info = new Dictionary<string, string>();
				foreach (string column in columns)
				{
					info[column] = dr[i].ToString();
					i++;
				}

				entireInfo.Add(info);
			}
			conn.Close();
			return entireInfo;
		}

		public override int? Create(IDictionary<string, string> data)
		{
			throw new NotImplementedException();
		}

		public override void Delete(int? id)
		{
			throw new NotImplementedException();
		}

		public override List<Dictionary<string, string>> GetAll()
		{
			throw new NotImplementedException();
		}

		public override void Update(IDictionary<string, string> data)
		{
			throw new NotImplementedException();
		}
	}
}
