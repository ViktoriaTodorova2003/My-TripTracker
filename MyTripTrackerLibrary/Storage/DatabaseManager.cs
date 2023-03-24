using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Interfaces;

namespace MyTripTrackerLibrary.Storage
{
	public class DatabaseManager : IStorageManager
	{
		const string DatabaseConnection = "server=mssqlstud.fhict.local;database=dbi500564_i500564vt;uid=dbi500564_i500564vt;password=Jck8skU3Xw;";
		UserRepository userRepository;
		TripRepository tripRepository;

		public UserRepository GetUserRepository()
		{
			if (this.userRepository == null)
			{
				this.userRepository = new UserRepository();
			}
			return this.userRepository;
		}

		public TripRepository GetTripRepository()
		{
			if (this.tripRepository == null)
			{
				this.tripRepository = new TripRepository();
			}
			return this.tripRepository;
		}

	}
}
