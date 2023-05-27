using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Exceptions
{
	public class ObjectCreationFailedException : Exception
	{
		public ObjectCreationFailedException(string message) : base(message)
		{

		}
	}
}
