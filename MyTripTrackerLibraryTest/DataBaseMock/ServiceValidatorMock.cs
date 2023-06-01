using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLibrary.Interfaces;

namespace MyTripTrackerLibraryTest.DataBaseMock.Storage
{
	public class ServiceValidatorMock : IServiceValidator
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
			if (resultEmail == false)
			{
				throw new InvalidDataException("Invalid email address!");
			}
			return resultEmail;
		}

		public bool ValidateFilledFields(string source)
		{
			return resultFilledFields;
		}

		public bool ValidatePassword(string source)
		{
			if (resultPassword == false)
			{
				throw new InvalidDataException("Password must contain at least 5 symbols");
			}
			return resultPassword;
		}

	}
}
