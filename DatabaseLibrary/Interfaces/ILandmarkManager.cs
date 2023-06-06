using DatabaseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Interfaces
{
	public interface ILandmarkManager
	{
		public Landmark AddLandmark(string name, int tripId);
		public List<Landmark> GetTripLandmarks(int? tripId);
	}
}
