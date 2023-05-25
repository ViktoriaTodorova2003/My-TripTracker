using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Models
{
	public class PositiveNote : Note
	{
		public PositiveNote(int id, string name, string description, int tripId)
			: base(id, name, description, tripId)
		{
			
		}
	}
}
