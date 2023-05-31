using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibraryTest.DataBaseMock.Storage
{
	public class DatabaseManagerMock : IStorageManager
	{
		public IUserRepository userRepositoryMock {get; set;}   

		public ConferenseRepository GetConferenceRepository()
		{
			throw new NotImplementedException();
		}

		public TripRepository GetTripRepository()
		{
			throw new NotImplementedException();
		}

		public NoteRepository GetNoteRepository()
		{
			throw new NotImplementedException();
		}

		public ILandmarkRepository GetLandmarkRepository()
		{
			return new LandmarkRepositoryMock();
		}

		public IUserRepository GetUserRepository()
		{
			return this.userRepositoryMock;
		}
	}
}
