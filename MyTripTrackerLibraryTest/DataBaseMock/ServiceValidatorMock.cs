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
		public bool resultEmail;
		public bool resultFilledFields;
		public bool resultPassword;

		public ServiceValidatorMock(bool resultEmail, bool resultFilledFields, bool resultPassword)
		{
			this.resultEmail = resultEmail;
			this.resultFilledFields = resultFilledFields;
			this.resultPassword = resultPassword;
		}

		public bool ValidateEmail(string source)
		{
			return resultEmail;
		}

		public bool ValidateFilledFields(string source)
		{
			return resultFilledFields;
		}

		public bool ValidatePassword(string source)
		{
			return resultPassword;
		}

	}
}
