using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Models;
using DatabaseLibrary.Storage;

namespace MyTripTrackerLibrary.Service
{
	public class NoteManager
	{
		IStorageManager databaseManager;

		public NoteManager(IStorageManager databaseManager)
		{
			this.databaseManager = databaseManager;
		}


		public Note AddNote(string name, string description, int tripId)
		{
			Note note = new Note(0, name, description, tripId);
			NoteRepository noteRepository = databaseManager.GetNoteRepository();
			noteRepository.Create(note);
			return note;
		}
	}
}
