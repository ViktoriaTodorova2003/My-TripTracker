using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Models;

namespace MyTripTrackerLibrary.Service
{
	public class TripRatingComparer : IComparer<Trip>
	{
		public int Compare(Trip? left, Trip? right)
		{
			return left.Rating.CompareTo(right.Rating);
		}
	}
}
