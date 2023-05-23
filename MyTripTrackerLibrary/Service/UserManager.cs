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
		public event EventHandler UserListUpdated;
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
			this.serviceValidator.ValidateEmail(email);

			User user = new User(null, name, email, password);
			UserRepository userRepository = databaseManager.GetUserRepository();
			Dictionary<string, string> data = new Dictionary<string, string>{
				{"name", name },
				{"email", email},
				{"password", BCrypt.Net.BCrypt.HashPassword(password) }};
			userRepository.Create(data);
			UserListUpdated?.Invoke(this, EventArgs.Empty);

			return user;
		}

		public void DeleteUser(string idAndEmail)
		{
			SetSelectedUser(idAndEmail);
			UserRepository userRepository = databaseManager.GetUserRepository();
			userRepository.Delete(selectedUser.Id);
			UserListUpdated?.Invoke(this, EventArgs.Empty);
		}

		public void EditUser(string newName, string newPassword)
		{
			this.serviceValidator.ValidateFilledFields(newName);
			this.serviceValidator.ValidateFilledFields(newPassword);
			this.serviceValidator.ValidatePassword(newPassword);

			UserRepository userRepository = databaseManager.GetUserRepository();
			Dictionary<string, string> data = new Dictionary<string, string>{
				{"userId", selectedUser.Id.ToString()},
				{"name", newName },
				{"password", newPassword }};
			userRepository.Update(data);
			//selectedUser.Id, newName, newPassword
		}

		public List<User> GetUsers()
		{
			users.Clear();
			UserRepository userRepository = databaseManager.GetUserRepository();
			foreach (Dictionary<string, string> userString in userRepository.GetAll())
			{
				User user = new User(int.Parse(userString["Id"]), userString["Name"], userString["Email"], userString["Password"]);
				users.Add(user);
			}
			return users;
		}

		public User? AuthenticateUser(string email, string password)
		{
			UserRepository userRepository = databaseManager.GetUserRepository();
			Dictionary<string, string> userString = userRepository.Get(email);
			if (userString == null || !BCrypt.Net.BCrypt.Verify(password, userString["Password"].ToString()))
			{
				return null;
			}
			return new User(int.Parse(userString["Id"]), userString["Name"], userString["Email"], userString["Password"]);
		}

	}
}
