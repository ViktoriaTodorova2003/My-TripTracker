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

/*		public void RemoveUser(User toBeDeleted)
		{		
			string sql = "DELETE FROM [User] WHERE Email= @userEmail;";
			var conn = DBconnection.GetConnection();
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@userEmail", toBeDeleted.Email);
			conn.Open();
			int effectedRows = cmd.ExecuteNonQuery();
			conn.Close();
		}

		public void UpdateUser(User toBeUpdated, string newName, string newPassword)
		{
			string sql = "UPDATE [User] SET Name = @name, Password = @password WHERE Email= @userEmail;";
			var conn = DBconnection.GetConnection();
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@userEmail", toBeUpdated.Email);
			cmd.Parameters.AddWithValue("@name", newName);
			cmd.Parameters.AddWithValue("@password", newPassword);
			conn.Open();
			int effectedRows = cmd.ExecuteNonQuery();
			conn.Close();
		}

		public List<User> DisplayUsers()
		{
			var conn = DBconnection.GetConnection();
			string sql = "SELECT Id, Name, Email, Password FROM [User];";
			SqlCommand cmd = new SqlCommand(sql, conn);
			conn.Open();
			SqlDataReader dr = cmd.ExecuteReader();
			List<User> allUsers = new List<User>();
			while (dr.Read())
			{
				var user = new User(dr[1].ToString(), dr[2].ToString(), dr[3].ToString());
				user.Id = (int)dr[0];
				allUsers.Add(user);
			}
			conn.Close();
			return allUsers;
		}*/
	}
}
