using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTripTrackerLibrary.Model;
using System.Data.SqlClient;
using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
//using BCrypt.Net;

namespace MyTripTrackerLibrary.Service
{
	public class UserManager
	{
		IStorageManager databaseManager;
		ServiceValidator serviceValidator;
		List<User> users = new List<User>();
		User selectedUser;

		public UserManager(IStorageManager databaseManager, ServiceValidator serviceValidator) 
		{
			this.databaseManager = databaseManager;
			this.serviceValidator = serviceValidator;
		}

		public void SetSelectedUser(string idAndEmail)
		{
			foreach(User u in users)
			{
				if ($"({u.Id}) {u.Email}" == idAndEmail)
				{
					selectedUser = u;
				}
			}
		}

		public User GetSelectedUser()
		{
			return selectedUser;
		}

		public User AddUser(string name, string email, string password)
		{
			this.serviceValidator.ValidateFilledFields(name);
			this.serviceValidator.ValidateFilledFields(email);
			this.serviceValidator.ValidatePassword(password);

			User user = new User(null, name, email, password);
			UserRepository userRepository = databaseManager.GetUserRepository();
			userRepository.CreateUser(name, email, BCrypt.Net.BCrypt.HashPassword(password));
			return user;
		}

		public void DeleteUser(string idAndEmail)
		{
			SetSelectedUser(idAndEmail);
			UserRepository userRepository = databaseManager.GetUserRepository();
			userRepository.RemoveUser(selectedUser.Id);
		}

		public void EditUser(string newName, string newPassword)
		{
			UserRepository userRepository = databaseManager.GetUserRepository();
			userRepository.UpdateUser(selectedUser.Id, newName, newPassword);
		}

		public List<User> GetUsers()
		{
			users.Clear();
			UserRepository userRepository = databaseManager.GetUserRepository();
			foreach (Dictionary<string, string> userString in userRepository.GetUsers())
			{
				User user = new User(int.Parse(userString["id"]), userString["name"], userString["email"], userString["password"]);
				users.Add(user);
			}
			return users;
		}

		public User? AuthenticateUser(string email, string password)
		{
			UserRepository userRepository = databaseManager.GetUserRepository();
			Dictionary<string, string> userString = userRepository.GetUserByEmail(email);
			if (userString == null || !BCrypt.Net.BCrypt.Verify(password, userString["password"].ToString()))
			{
				return null;
			}
			//var test = !BCrypt.Net.BCrypt.Verify(password, userString["password"].ToString());
			return new User(int.Parse(userString["id"]), userString["name"], userString["email"], userString["password"]);
		}

	}
}
