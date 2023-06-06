using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Models;

namespace MyTripTrackerLibraryTest.DataBaseMock
{
	public class LandmarkManagerMock : ILandmarkManager
	{
		public Landmark AddLandmark(string name, int tripId)
		{
			throw new NotImplementedException();
		}

		public List<Landmark> GetTripLandmarks(int? tripId)
		{
			throw new NotImplementedException();
		}
	}
}
