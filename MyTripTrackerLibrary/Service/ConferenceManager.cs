using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
//using MyTripTrackerLibrary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Models;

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
			
			return repository.Create(conference);
		}


	}
}
