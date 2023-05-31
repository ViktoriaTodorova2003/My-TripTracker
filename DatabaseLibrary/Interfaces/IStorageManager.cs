using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Storage;

namespace DatabaseLibrary.Interfaces
{
	public interface IStorageManager
	{
		//IUserRepository userRepositoryMock { get; set; }

		public IUserRepository GetUserRepository();
		public TripRepository GetTripRepository();
		public ILandmarkRepository GetLandmarkRepository();
		public ConferenseRepository GetConferenceRepository();
		public NoteRepository GetNoteRepository();
	}
}
