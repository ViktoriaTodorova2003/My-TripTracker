using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTripTrackerLibrary.Model;
using System.Data.SqlClient;
using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;

namespace MyTripTrackerLibrary.Service
{
	public class UserManager
	{
		IStorageManager databaseManager;
		List<User> users = new List<User>();
		User selectedUser;

		public UserManager(IStorageManager databaseManager) 
		{
			this.databaseManager = databaseManager;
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

		public void AddUser(string name, string email, string password)
		{
			//User user = new User(name, email, password);
			UserRepository userRepository = databaseManager.GetUserRepository();
			userRepository.CreateUser(name, email, password);
		}

		/*public void DeleteUser(string idAndEmail)
		{
			SetSelectedUser(idAndEmail);
			UserRepository userRepository = databaseManager.GetUserRepository();
			userRepository.RemoveUser(selectedUser);
		}

		public void EditUser( string newName, string newPassword)
		{
			UserRepository userRepository = databaseManager.GetUserRepository();
			userRepository.UpdateUser(selectedUser, newName, newPassword);
		}

		public List<User> GetUsers()
		{
			users.Clear();
			UserRepository userRepository = databaseManager.GetUserRepository();
			foreach (User user in userRepository.DisplayUsers()) 
			{
				users.Add(user);
			}
			return users;
		}*/

	}
}
