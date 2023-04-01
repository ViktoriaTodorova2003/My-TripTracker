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
	public class UserRepository : AbsractRepository
	{
		public int? Create(IDictionary<string, string> data)
		{
			string sql = "INSERT INTO [User] (Name, Email, Password) VALUES (@name, @email, @password)";
			return this.processCreate(sql, data);
		}

		public void Delete(int? id)
		{
			this.processDelete(id, "User");
		}

		public void Update(IDictionary<string, string> data)
		{
			//BCrypt.Net.BCrypt.HashPassword(newPassword)

			string sql = "";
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
			this.processCreate(sql, data);
		}

		public List<Dictionary <string, string>> GetAll()
		{
			List<string> columns = new List<string> { "Id", "Name", "Email", "Password" };
			return this.processList(columns, "User");
		}

		public Dictionary<string, string>? Get(string email) 
		{
			List<string> columns = new List<string> { "Id", "Name", "Email", "Password" };
			return this.processGet("Email", email, columns, "User");
/*			Dictionary<string, string> user;
			var conn = DBconnection.GetConnection();
			string sql = "SELECT Id, Name, Email, Password FROM [User] WHERE Email = @email";
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@email", email);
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
			return null;*/
		}
	}
}
