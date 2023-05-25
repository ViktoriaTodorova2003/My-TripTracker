using DatabaseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Interfaces
{
	public interface ILandmarkRepository
	{
		public List<Landmark> GetBy(int? id);
		public int? CreateLandmark(Landmark landmark);
	}
}
