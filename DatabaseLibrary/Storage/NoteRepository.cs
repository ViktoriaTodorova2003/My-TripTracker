using DatabaseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Storage
{
	public class NoteRepository : AbsractRepository
	{
		public int? Create(Note note)
		{
			Dictionary<string, string> data = new Dictionary<string, string> {
				{"name", note.Name },
				{"description", note.Description },
				{"tripId", note.TripId.ToString() }
			};
			string sql = "INSERT INTO [Note] (Name, Description, TripId) OUTPUT INSERTED.ID VALUES (@name, @description, @tripId)";
			return this.processCreate(sql, data);
		}

		public override void Delete(int? id)
		{
			throw new NotImplementedException();
		}

		/*public override List<Dictionary<string, string>> GetAll()
		{
			throw new NotImplementedException();
		}*/

		/*public override void Update(IDictionary<string, string> data)
		{
			throw new NotImplementedException();
		}*/
	}

}

