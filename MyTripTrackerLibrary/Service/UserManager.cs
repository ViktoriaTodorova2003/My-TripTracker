using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using MyTripTrackerLibrary.Model;
using System.Data.SqlClient;
using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using DatabaseLibrary.Models;

//using BCrypt.Net;

namespace MyTripTrackerLibrary.Service
{
	public class UserManager
	{
		public event EventHandler UserListUpdated;
		IStorageManager databaseManager;
		IServiceValidator serviceValidator;
		List<User> users = new List<User>();
		User selectedUser;

		public UserManager(IStorageManager databaseManager, IServiceValidator serviceValidator) 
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
			IUserRepository userRepository = databaseManager.GetUserRepository();
			int? id = userRepository.Create(user);
			user.Id = (int)id;
			UserListUpdated?.Invoke(this, EventArgs.Empty);

			return user;
		}

		public void DeleteUser(string idAndEmail)
		{
			SetSelectedUser(idAndEmail);
			IUserRepository userRepository = databaseManager.GetUserRepository();
			userRepository.Delete(selectedUser.Id);
			UserListUpdated?.Invoke(this, EventArgs.Empty);
		}

		public void EditUser(string newName, string newPassword)
		{
			this.serviceValidator.ValidateFilledFields(newName);
			this.serviceValidator.ValidateFilledFields(newPassword);
			this.serviceValidator.ValidatePassword(newPassword);

			UserRepository userRepository = (UserRepository)databaseManager.GetUserRepository();
			User updatedUser = new User(selectedUser.Id, newName, selectedUser.Email, newPassword.ToString());
			
			userRepository.Update(updatedUser);
			//selectedUser.Id, newName, newPassword
		}

		public List<User>? GetUsers()
		{
			users.Clear();
			IUserRepository userRepository = databaseManager.GetUserRepository();
			List<User> repositoryUsers = userRepository.GetAll();
			if (repositoryUsers == null)
			{
				return null;
			}
			foreach (User u in userRepository.GetAll())
			{			
				users.Add(u);
			}
			return users;
		}

		public User? AuthenticateUser(string email, string password)
		{
			UserRepository userRepository = (UserRepository)databaseManager.GetUserRepository();
			User user = userRepository.Get(email);
			Console.WriteLine(user.Password);
			if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.Password))
			{
				return null;
			}
			return user;
		}

	}
}
