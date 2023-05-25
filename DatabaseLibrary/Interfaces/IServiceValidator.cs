using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Interfaces
{
	public interface IServiceValidator
	{
		public bool ValidateFilledFields(string source);
		public bool ValidatePassword(string source);
		public bool ValidateEmail(string source);
	}
}
