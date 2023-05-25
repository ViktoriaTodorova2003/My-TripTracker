using DatabaseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLibrary.Interfaces
{
	public interface IUserRepository
	{
		public int? Create(User user);
		public void Delete(int? id);
		public void Update(User user);
		public List<User> GetAll();
		public User? Get(string email);


	}
}
