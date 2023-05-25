using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibraryTest.DataBaseMock.Storage
{
	public class LandmarkRepositoryMock : ILandmarkRepository
	{
		public int? CreateLandmark(Landmark landmark)
		{
			throw new NotImplementedException();
		}

		public List<Landmark> GetBy(int? id)
		{
			return new List<Landmark> {
				new Landmark(1, "landmark-1", 1), new Landmark(2, "landmark-2", 1), new Landmark(3, "landmark-3", 1)
			};
		}
	}
}

