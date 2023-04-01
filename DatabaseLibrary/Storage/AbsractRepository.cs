using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Storage
{
	public class AbsractRepository
	{
		protected int? processCreate(string sql, IDictionary<string, string> data)
		{
			var conn = DBconnection.GetConnection();
			SqlCommand cmd = new SqlCommand(sql, conn);

			foreach (var item in data)
			{
				cmd.Parameters.AddWithValue("@" + item.Key, item.Value);
			}
			conn.Open();
			cmd.ExecuteNonQuery();
			conn.Close();
			// TODO return id
			return null;
		}

		protected List<Dictionary<string, string>> processList(List<string> columns, string tableName)
		{
			Dictionary<string, string> info;
			var conn = DBconnection.GetConnection();
			string sql = this.CreateSelectQuery(columns, tableName);
			SqlCommand cmd = new SqlCommand(sql, conn);
			conn.Open();
			SqlDataReader dr = cmd.ExecuteReader();
			List<Dictionary<string, string>> entireInfo = new List<Dictionary<string, string>>();
			while (dr.Read())
			{
				int i = 0;
				info = new Dictionary<string, string>();
				foreach(string column in columns)
				{
					info[column] = dr[i].ToString();
					i++;
				}

				entireInfo.Add(info);
			}
			conn.Close();
			return entireInfo;
		}

		protected void processDelete(int? id, string tableName)
		{
			string sql = $"DELETE FROM [{tableName}] WHERE Id = @id;";
			var conn = DBconnection.GetConnection();
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@id", id);
			conn.Open();
			int effectedRows = cmd.ExecuteNonQuery();
			conn.Close();
		}

		protected void Update(string sql, IDictionary<string, string> data)
		{
			var conn = DBconnection.GetConnection();
			SqlCommand cmd = new SqlCommand(sql, conn);

			foreach (var item in data)
			{
				cmd.Parameters.AddWithValue("@" + item.Key, item.Value);
			}
			conn.Open();
			cmd.ExecuteNonQuery();
			conn.Close();
		}

		private string CreateSelectQuery(List<string> columns, string tableName)
		{
			string sql = "SELECT ";
			foreach (string column in columns)
			{
				sql += column + ", ";
			}

			char[] charsToTrim = { ',', ' ' };
			sql = sql.Trim(charsToTrim);
			sql += $" FROM [{tableName}];";

			return sql;
		}
	}
}
