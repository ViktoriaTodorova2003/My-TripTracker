using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
using MyTripTrackerLibrary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Service
{
	public class ConferenceManager
	{
		IStorageManager databaseManager;

		public ConferenceManager(IStorageManager databaseManager)
		{
			this.databaseManager = databaseManager;
		}

		public int? AddConference(Conference conference)
		{
			ConferenseRepository repository = this.databaseManager.GetConferenceRepository();
			Dictionary<string, string> data = new Dictionary<string, string>
			{
				{ "name", conference.Name }
			};
			return repository.Create(data);
		}


	}
}
