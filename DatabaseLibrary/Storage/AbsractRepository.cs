using DatabaseLibrary.Exceptions;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DatabaseLibrary.Storage
{
	public abstract class AbsractRepository
	{
		//public abstract int? Create(IDictionary<string, string> data);
		public abstract void Delete(int? id);
		//public abstract void Update(IDictionary<string, string> data);
		//public abstract List<Dictionary<string, string>> GetAll();

		protected int? processCreate(string sql, IDictionary<string, string> data)
		{

			var conn = DBconnection.GetConnection();

			try { 			
				SqlCommand cmd = new SqlCommand(sql, conn);

				foreach (var item in data)
				{
					cmd.Parameters.AddWithValue("@" + item.Key, item.Value);
				}
				conn.Open();
				/*int id= cmd.ExecuteNonQuery();*/
				Int32 id = (Int32)cmd.ExecuteScalar();
				conn.Close();
				return id;
			}
			catch (Exception exception)
			{
				conn.Close();
				 //Log Error? ... and don't show the client system info
				throw new ItemCreationException();
			}
		}

		protected void processUpdate(string sql, IDictionary<string, string> data)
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

		protected List<Dictionary<string, string>> processList(List<string> columns, string tableName, bool tripByUser, int? userId)
		{
			Dictionary<string, string> info;
			var conn = DBconnection.GetConnection();
			string sql = this.CreateSelectQuery(columns, tableName, tripByUser, userId);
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

		/*protected List<Dictionary<string, string>> processGetByTripId(List<string> columns, string tableName, Dictionary<string, string> where)
		{
			Dictionary<string, string> info;
			var conn = DBconnection.GetConnection();
			string sql = "";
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
		}*/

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

		protected Dictionary<string, string>? processGet(string idName, string id, List<string> columns, string tableName)
		{
			Dictionary<string, string> user;
			var conn = DBconnection.GetConnection();
			string sql = this.CreateGetQueary(columns, tableName, idName, id);
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue($"@{idName}", id);
			conn.Open();
			SqlDataReader dr = cmd.ExecuteReader();
			user = new Dictionary<string, string>();

			if (dr.Read())
			{
				int i = 0;
				Dictionary<string, string> info = new Dictionary<string, string>();
				foreach (string column in columns)
				{
					info[column] = dr[i].ToString();
					i++;
				}
				conn.Close();
				return info;
			}
			conn.Close();
			return null;
		}

		protected string CreateSelectQuery(List<string> columns, string tableName, bool tripsByUser, int? userId)
		{
			string sql = "SELECT ";
			foreach (string column in columns)
			{
				sql += column + ", ";
			}

			char[] charsToTrim = { ',', ' ' };
			sql = sql.Trim(charsToTrim);
			sql += $" FROM [{tableName}];";

			if (tripsByUser) 
			{
				char[] charsToTrimNow = { ';'};
				sql = sql.Trim(charsToTrimNow);

				sql += $" WHERE UserId = {userId}";
			}

			return sql;
		}

		private string CreateGetQueary(List<string> columns, string tableName, string name, string value)
		{
			string sql = this.CreateSelectQuery(columns, tableName, false, null);
			char[] charsToTrim = { ';' };
			sql = sql.Trim(charsToTrim);
			sql += $" WHERE {name} = @{name};";
			return sql;
		}
	}
}