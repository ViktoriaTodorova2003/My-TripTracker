using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Models;
using MyTripTrackerLibrary.Service;
using MyTripTrackerLibraryTest.DataBaseMock.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTripTrackerLibraryTest.DataBaseMock;

namespace MyTripTrackerLibraryTest
{
	[TestClass]
	public class UserManagerTest
	{


		[TestMethod]
		public void AddUser_MainCaseScenario()
		{
			List<User> expected = new List<User> {
				new User(1, "user-1", "user1@test.com", "11111111"), new User(2, "user-2", "user2@test.com", "22222222"), new User(3, "user-3", "user3@test.com", "33333333")
			};
			int userId = 55;

			IUserRepository userRepositoryMock = new UserRepositoryMock(userId, expected);
			DatabaseManagerMock storageManagerMock = new DatabaseManagerMock();
			storageManagerMock.userRepositoryMock = userRepositoryMock;
			IServiceValidator serviceValidatorMock = new ServiceValidatorMock(true, true, true);
			UserManager userManager = new UserManager(storageManagerMock, serviceValidatorMock);
			string userName = "Sydney";
			string userEmail = "sydney@test.com";
			string userPassword = "1122334455";

			User testUser = userManager.AddUser(userName, userEmail, userPassword);

			Assert.AreEqual(55, testUser.Id);
			Assert.AreEqual("Sydney", testUser.Name);
			Assert.AreEqual("sydney@test.com", testUser.Email);
			Assert.AreEqual("1122334455", testUser.Password);

		}

		[TestMethod]
		public void AddUser_InvalidEmail() 
		{
			List<User> expected = new List<User> {
				new User(1, "user-1", "user1@test.com", "11111111"), new User(2, "user-2", "user2@test.com", "22222222"), new User(3, "user-3", "user3@test.com", "33333333")
			};
			int userId = 55;

			IUserRepository userRepositoryMock = new UserRepositoryMock(userId, expected);
			DatabaseManagerMock storageManagerMock = new DatabaseManagerMock();
			storageManagerMock.userRepositoryMock = userRepositoryMock;
			IServiceValidator serviceValidatorMock = new ServiceValidatorMock(false, true, true);
			UserManager userManager = new UserManager(storageManagerMock, serviceValidatorMock);
			string userName = "Sydney";
			string userEmail = "sydney";
			string userPassword = "1122334455";

			//User testUser = userManager.AddUser(userName, userEmail, userPassword);

			Assert.ThrowsException<InvalidDataException>(() => userManager.AddUser(userName, userEmail, userPassword), "Invalid email address!");
		}

		[TestMethod]
		public void AddUser_InvalidPassword()
		{
			List<User> expected = new List<User> {
				new User(1, "user-1", "user1@test.com", "11111111"), new User(2, "user-2", "user2@test.com", "22222222"), new User(3, "user-3", "user3@test.com", "33333333")
			};
			int userId = 55;

			IUserRepository userRepositoryMock = new UserRepositoryMock(userId, expected);
			DatabaseManagerMock storageManagerMock = new DatabaseManagerMock();
			storageManagerMock.userRepositoryMock = userRepositoryMock;
			IServiceValidator serviceValidatorMock = new ServiceValidatorMock(true, true, false);
			UserManager userManager = new UserManager(storageManagerMock, serviceValidatorMock);
			string userName = "Sydney";
			string userEmail = "sydney@email.com";
			string userPassword = "123";

			//User testUser = userManager.AddUser(userName, userEmail, userPassword);

			Assert.ThrowsException<InvalidDataException>(() => userManager.AddUser(userName, userEmail, userPassword), "Password must contain at least 5 symbols");
		}

		[TestMethod]
		public void GetUsers_MainCaseScenario()
		{
			List<User> expected = new List<User> {
				new User(1, "user-1", "user1@test.com", "11111111"), new User(2, "user-2", "user2@test.com", "22222222"), new User(3, "user-3", "user3@test.com", "33333333")
			};
			int userId = 55;

			IUserRepository userRepositoryMock = new UserRepositoryMock(userId, expected);
			DatabaseManagerMock storageManagerMock = new DatabaseManagerMock();
			storageManagerMock.userRepositoryMock = userRepositoryMock;
			IServiceValidator serviceValidatorMock = new ServiceValidatorMock(true, true, true);
			UserManager userManager = new UserManager(storageManagerMock, serviceValidatorMock);
			List<User> list = userManager.GetUsers();



			for (int i = 0; i < expected.Count; i++)
			{
				Assert.AreEqual(expected[i].Id, list[i].Id);
				Assert.AreEqual(expected[i].Name, list[i].Name);
				Assert.AreEqual(expected[i].Email, list[i].Email);
				Assert.AreEqual(expected[i].Password, list[i].Password);
			}

		}

		[TestMethod]
		public void GetUsers_UsersListIsNull()
		{

			List<User>? expected = null;
			int userId = 5;

			IUserRepository userRepositoryMock = new UserRepositoryMock(userId, expected);
			DatabaseManagerMock storageManagerMock = new DatabaseManagerMock();
			storageManagerMock.userRepositoryMock = userRepositoryMock;
			IServiceValidator serviceValidatorMock = new ServiceValidatorMock(true, true, true);
			UserManager userManager = new UserManager(storageManagerMock, serviceValidatorMock);
			List<User>? list = userManager.GetUsers();

			Assert.IsNull(list);

			/*List<User>? expected = null;
			
			int userId = 5;

			IUserRepository userRepositoryMock = new UserRepositoryMock(userId, expected);
			DatabaseManagerMock storageManagerMock = new DatabaseManagerMock();
			storageManagerMock.userRepositoryMock = userRepositoryMock;
			IServiceValidator serviceValidatorMock = new ServiceValidatorMock(true, true, true);
			UserManager userManager = new UserManager(storageManagerMock, serviceValidatorMock);
			List<User>? list = userManager.GetUsers();*/

			/*			Assert.AreEqual(expected[0].Id, list[0].Id);
						Assert.AreEqual(expected[0].Name, list[0].Name);
						Assert.AreEqual(expected[0].Email, list[0].Email);
						Assert.AreEqual(expected[0].Password, list[0].Password);*/

		}
	}
}
