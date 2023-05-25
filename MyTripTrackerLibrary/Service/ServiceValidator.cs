using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using DatabaseLibrary.Interfaces;

namespace MyTripTrackerLibrary.Service
{
	public class ServiceValidator : IServiceValidator
	{
		public bool ValidateFilledFields(string source)
		{
			if (source == null || source == "")
			{
				throw new InvalidDataException("Please, fill in required field");
			}
			return true;
		}

		public bool ValidatePassword(string source)
		{
			this.ValidateFilledFields(source);
			if (source.Count() <= 4)
			{
				throw new InvalidDataException("Password must contain at least 5 symbols");
			}
			return true;
		}

		public bool ValidateEmail(string source)
		{
			this.ValidateFilledFields(source);
			string emailRegex = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";
			if (!Regex.IsMatch(source, emailRegex))
			{
				throw new InvalidDataException("Invalid email address!");
			}
			return true;
		}

		public bool ValidateSelectedItem(int source)
		{
			if (source < 0)
			{
				throw new InvalidDataException("Please, select a user");
			}
			return true;
		}
	}
}
