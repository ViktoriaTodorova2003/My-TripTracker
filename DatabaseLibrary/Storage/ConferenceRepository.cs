//using MyTripTrackerLibrary.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Storage
{
	public class ConferenseRepository : AbsractRepository
	{

		public override int? Create(IDictionary<string, string> data)
		{
			string sql = "INSERT INTO [Conference] (Name) OUTPUT INSERTED.ID VALUES (@Name)";
			return this.processCreate(sql, data);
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
