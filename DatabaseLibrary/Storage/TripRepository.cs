//using MyTripTrackerLibrary.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Storage
{
	public class TripRepository : AbsractRepository
	{

		public int? Create(IDictionary<string, string> data)
		{
			string sql = "INSERT INTO [Trip] (UserId, Destination, Type, Hotel, Landmarks, Rating) VALUES (@userId, @destination, @type, @hotel, @landmarks, @rating)";
			return this.processCreate(sql, data);
		}

		public List<Dictionary<string, string>> GetAll()
		{
			List<string> columns = new List<string> {"Id", "Destination", "Hotel", "Landmarks", "Rating"};
			return this.processList(columns, "Trip");
		}

		public void Delete(int id)
		{
			this.processDelete(id, "Trip");
		}
	}
}
