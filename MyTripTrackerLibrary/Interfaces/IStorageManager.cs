using MyTripTrackerLibrary.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Interfaces
{
	public interface IStorageManager
	{
		public UserRepository GetUserRepository();
		public TripRepository GetTripRepository();
	}
}
