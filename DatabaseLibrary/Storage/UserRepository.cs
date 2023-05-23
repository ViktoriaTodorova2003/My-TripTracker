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
		public override int? Create(IDictionary<string, string> data)
		{
			string sql = "INSERT INTO [User] (Name, Email, Password) OUTPUT INSERTED.ID VALUES (@name, @email, @password)";
			return this.processCreate(sql, data);
		}

		public override void Delete(int? id)
		{
			this.processDelete(id, "User");
		}

		public override void Update(IDictionary<string, string> data)
		{

			string sql = "";
			data["password"].ToString();
			if (data["password"].ToString() == "")
			{
				sql = "UPDATE [User] SET Name = @name WHERE Id = @userId ;";
			}
			else
			{
				data["password"] = BCrypt.Net.BCrypt.HashPassword(data["password"].ToString());
				sql = "UPDATE [User] SET Name = @name, Password = @password WHERE Id = @userId;";
			}
			this.processUpdate(sql, data);
		}

		public override List<Dictionary <string, string>> GetAll()
		{
			List<string> columns = new List<string> { "Id", "Name", "Email", "Password" };
			return this.processList(columns, "User");
		}

		public Dictionary<string, string>? Get(string email) 
		{
			List<string> columns = new List<string> { "Id", "Name", "Email", "Password" };
			return this.processGet("Email", email, columns, "User");
		}
	}
}
