using MyTripTrackerLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Model
{
	public class User
	{

		public int Id { get; set; } 
		public string Name { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }

		public User(string name, string email, string password) 
		{

			this.Name = name;
			this.Email = email;
			this.Password = password;
		}

		public string GetSearchBarInfo()
		{
			return $"{Id}, {Name}, {Email}";
		}



/*		public void AddUser(string name, string email, string password )
		{
			User user = new User(name, email, password);
		}*/
	}
}
