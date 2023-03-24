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
using MyTripTrackerLibrary.Model;

namespace MyTripTrackerForms.UserControls
{
	public partial class ViewUsersUC : UserControl
	{
		UserManager userManager;
		public ViewUsersUC(UserManager userManager)
		{
			InitializeComponent();
			this.userManager = userManager;

			btnSearch.FlatStyle = FlatStyle.Flat;
			btnSearch.FlatAppearance.BorderSize = 0;

			btnShowAll.FlatStyle = FlatStyle.Flat;
			btnShowAll.FlatAppearance.BorderSize = 0;

			btnDelete.FlatStyle = FlatStyle.Flat;
			btnDelete.FlatAppearance.BorderSize = 0;

			btnEdit.FlatStyle = FlatStyle.Flat;
			btnEdit.FlatAppearance.BorderSize = 0;
		}

		private void ViewUsersUC_Load(object sender, EventArgs e)
		{
/*			lbUsers.Items.Clear();
			foreach (User u in userManager.GetUsers())
			{
				lbUsers.Items.Add($"({u.Id}) {u.Email}");
			}*/
		}

		private void btnSearch_Click(object sender, EventArgs e)
		{
/*			lbUsers.Items.Clear();
			foreach (User u in this.userManager.GetUsers())
			{
				if (u.GetSearchBarInfo().ToLower().Contains(tbSearchBar.Text.ToLower()))
				{
					lbUsers.Items.Add($"({u.Id}) {u.Email}");
				}
			}

			if (lbUsers.Items.Count == 0)
			{
				MessageBox.Show("No such user was found");
			}*/
		}

		private void btnShowAll_Click(object sender, EventArgs e)
		{
/*			lbUsers.Items.Clear();
			foreach (User u in userManager.GetUsers())
			{
				lbUsers.Items.Add($"({u.Id}) {u.Email}");
			}*/
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
/*			userManager.DeleteUser(lbUsers.Text);
			lbUsers.Items.Clear();
			foreach (User u in userManager.GetUsers())
			{
				lbUsers.Items.Add($"({u.Id}) {u.Email}");
			}*/
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			userManager.SetSelectedUser(lbUsers.Text);
			var EditUser = new EditUser(this.userManager, this);
			EditUser.Show();
		}
	}
}
