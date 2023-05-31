using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibraryTest.DataBaseMock
{
	public class UserRepositoryMock : IUserRepository
	{
		private int userId;
		private List<User>? users;

		public UserRepositoryMock(int userId, List<User>? users) {
			this.userId = userId;
			this.users = users;
		}

		public int? Create(User user)
		{
			return userId;
		}

		public void Delete(int? id)
		{
			throw new NotImplementedException();
		}

		public User? Get(string email)
		{
			throw new NotImplementedException();
		}

		public List<User> GetAll()
		{
			return users.ToList();
			/*return new List<User> {
				new User(1, "user-1", "user1@test.com", "11111111"), new User(2, "user-2", "user2@test.com", "22222222"), new User(3, "user-3", "user3@test.com", "33333333")
			};*/
		}

		public void Update(User user)
		{
			throw new NotImplementedException();
		}
	}
}
