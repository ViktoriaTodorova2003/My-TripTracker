using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Interfaces;

namespace MyTripTrackerLibraryTest.DataBaseMock.Storage
{
	internal class ServiceValidatorMock : IServiceValidator
	{
		public bool ValidateEmail(string source)
		{
			return true;
		}

		public bool ValidateFilledFields(string source)
		{
			return true;
		}

		public bool ValidatePassword(string source)
		{
			return true;
		}

	}
}
