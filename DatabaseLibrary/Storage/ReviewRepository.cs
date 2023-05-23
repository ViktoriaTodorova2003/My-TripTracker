using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Storage
{
	public class ReviewRepository : AbsractRepository
	{

		public int? CreateReview(IDictionary<string, string> data)
		{
			string sql = "INSERT INTO [Review] (Description, Rating, TripId) OUTPUT INSERTED.ID VALUES (@description, @rating, '100')";
			return this.processCreate(sql, data);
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
