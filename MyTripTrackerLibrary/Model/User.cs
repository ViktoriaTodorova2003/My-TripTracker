using DatabaseLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Model
{
	public class User
	{

		public int? Id { get; set; } 
		public string Name { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }

		public User(int? id, string name, string email, string password) 
		{
			this.Id = id;
			this.Name = name;
			this.Email = email;
			this.Password = password;
		}

		public User( )
		{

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
