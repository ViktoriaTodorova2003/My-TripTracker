using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Model
{
	public class User
	{
		int id;
		string name;
		string email;
		string password;

		public User(int id, string name, string email, string password) 
		{
			this.id = id;
			this.name = name;
			this.email = email;
			this.password = password;
		}

		public void AddUser(int id, string name, string email, string password )
		{
			User user = new User(id, name, email, password);
		}
	}
}
