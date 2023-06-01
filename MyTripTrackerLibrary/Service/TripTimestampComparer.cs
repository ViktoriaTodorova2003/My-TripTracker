using DatabaseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Service
{
	public class TripTimestampComparer : IComparer<Trip>
	{
		public int Compare(Trip? left, Trip? right)
		{
			/*DateTime timestampLeft = DateTime.ParseExact(left.Timestamp, "yyyyMMddHHmmssffffff", CultureInfo.InvariantCulture);
			DateTime timestampRight = DateTime.ParseExact(right.Timestamp, "yyyyMMddHHmmssffffff", CultureInfo.InvariantCulture);

			return timestampLeft.CompareTo(timestampRight);*/

			return left.Timestamp.CompareTo(right.Timestamp);
		}
	}
}
