using MyTripTrackerLibrary.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using MyTripTrackerLibrary.Model;
using DatabaseLibrary.Models;

namespace MyTripTrackerForms
{
	public partial class UsersList : Form
	{
		UserManager userManager;
		public UsersList(UserManager userManager)
		{
			InitializeComponent();
			this.userManager = userManager;
			this.userManager.UserListUpdated += new EventHandler(ReloadUsers);

		}

		private void UsersList_Load(object sender, EventArgs e)
		{
			lbUsersList.Items.Clear();
			foreach (User u in userManager.GetUsers())
			{
				lbUsersList.Items.Add($"({u.Id}) {u.Email}");
			}
		}

		private void ReloadUsers(object senser, EventArgs e)
		{
			lbUsersList.Items.Clear();
			foreach (User u in userManager.GetUsers())
			{
				lbUsersList.Items.Add($"({u.Id}) {u.Email}");
			}
		}
	}
}
