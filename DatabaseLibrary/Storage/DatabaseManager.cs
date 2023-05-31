using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using DatabaseLibrary.Interfaces;

namespace DatabaseLibrary.Storage
{
	public class DatabaseManager : IStorageManager
	{
		const string DatabaseConnection = "server=mssqlstud.fhict.local;database=dbi500564_i500564vt;uid=dbi500564_i500564vt;password=Jck8skU3Xw;";
		UserRepository userRepository;
		TripRepository tripRepository;
		LandmarkRepository landmarkRepository;
		ConferenseRepository conferenseRepository;
		NoteRepository noteRepository;

		//public IUserRepository userRepositoryMock { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

		public IUserRepository GetUserRepository()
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

		public ILandmarkRepository GetLandmarkRepository()
		{
			if (this.landmarkRepository == null)
			{
				this.landmarkRepository = new LandmarkRepository();
			}
			return this.landmarkRepository;
		}

		public ConferenseRepository GetConferenceRepository()
		{
			if (this.conferenseRepository == null)
			{
				this.conferenseRepository = new ConferenseRepository();
			}
			return this.conferenseRepository;
		}
		public NoteRepository GetNoteRepository()
		{
			if (this.noteRepository == null)
			{
				this.noteRepository = new NoteRepository();
			}
			return this.noteRepository;
		}

	}
}
