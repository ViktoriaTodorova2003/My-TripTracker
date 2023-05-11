using MyTripTrackerLibrary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.EventHandlers
{
	public class AddConferenceHandler
	{
		public int AddConference(Conference conference)
		{
			//create conference and return id
			Console.WriteLine(conference.Name);
			return 1;
		}
	}
}
