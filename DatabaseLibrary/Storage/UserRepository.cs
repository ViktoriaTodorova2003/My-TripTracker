using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Interfaces;
//using MyTripTrackerLibrary.Model;

namespace DatabaseLibrary.Storage
{
	public class UserRepository
	{
		public void CreateUser(string name, string email, string password)
		{
			var conn = DBconnection.GetConnection();
			string sql = "INSERT INTO [User] (Name, Email, Password) VALUES (@name, @email, @password)";
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@name", name);
			cmd.Parameters.AddWithValue("@email", email);
			cmd.Parameters.AddWithValue("@password", password);
			conn.Open();
			int effectedRows = cmd.ExecuteNonQuery();
			conn.Close();
		}

		//TODO Fix this
		public void RemoveUser(int? userId)
		{
			string sql = "DELETE FROM [User] WHERE Id= @userId;";
			var conn = DBconnection.GetConnection();
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@userId", userId);
			conn.Open();
			int effectedRows = cmd.ExecuteNonQuery();
			conn.Close();
		}

		public void UpdateUser(int? userId, string newName, string newPassword)
		{
			string sql = "UPDATE [User] SET Name = @name, Password = @password WHERE Id = @userId;";
			var conn = DBconnection.GetConnection();
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@userId", userId);
			cmd.Parameters.AddWithValue("@name", newName);
			cmd.Parameters.AddWithValue("@password", newPassword);
			conn.Open();
			int effectedRows = cmd.ExecuteNonQuery();
			conn.Close();
		}

		public List<Dictionary<string, string>> GetUsers()
		{
			Dictionary<string, string> user;
			var conn = DBconnection.GetConnection();
			string sql = "SELECT Id, Name, Email, Password FROM [User];";
			SqlCommand cmd = new SqlCommand(sql, conn);
			conn.Open();
			SqlDataReader dr = cmd.ExecuteReader();
			List<Dictionary<string, string>> allUsersString = new List<Dictionary<string, string>>();
			while (dr.Read())
			{
				user = new Dictionary<string, string>();
				//var user = new User(dr[1].ToString(), dr[2].ToString(), dr[3].ToString());
				//user.Id = (int)dr[0];
				user["id"] = dr[0].ToString();
				user["name"] = dr[1].ToString();
				user["email"] = dr[2].ToString();
				user["password"] = dr[3].ToString();

				allUsersString.Add(user);
			}
			conn.Close();
			return allUsersString;
		}

		public Dictionary<string, string>? AuthenticateUser(string email, string password) 
		{
			Dictionary<string, string> user;
			var conn = DBconnection.GetConnection();
			string sql = "SELECT Id, Name, Email, Password FROM [User] WHERE Email = @email AND Password = @password;";
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@email", email);
			cmd.Parameters.AddWithValue("@password", password);
			conn.Open();
			SqlDataReader dr = cmd.ExecuteReader();
			user = new Dictionary<string, string>();
			if (dr.Read())
			{				
				user["id"] = dr[0].ToString();
				user["name"] = dr[1].ToString();
				user["email"] = dr[2].ToString();
				user["password"] = dr[3].ToString();
				conn.Close();
				return user;
			}
			return null;
		}
	}
}
