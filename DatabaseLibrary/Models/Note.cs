using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Models
{
	public class Note
	{
		private int id;
		private string name;
		private string description;
		private int tripId;

		public int Id {
			get { return id; }
			set { id = value; }
		}

		public string Name
		{ 
			get { return name; } 
			set { name = value; } 
		}

		public string Description
		{
			get { return description; }
			set { description = value; }
		}

		public int TripId
		{
			get { return tripId; }
			set { tripId = value; }
		}

		public Note(int id, string name, string description, int tripId ) 
		{ 
			this.Id = id;
			this.Name = name;
			this.Description = description;
			this.TripId = tripId;
		}


}
}
