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

namespace MyTripTrackerForms.UserControls
{
	public partial class AddUserUC : UserControl
	{
		UserManager userManager;

		public AddUserUC(UserManager userManager)
		{
			InitializeComponent();
			this.userManager = userManager;

			btnCreateUser.FlatStyle = FlatStyle.Flat;
			btnCreateUser.FlatAppearance.BorderSize = 0;

			btnSeeUsers.FlatStyle = FlatStyle.Flat;
			btnSeeUsers.FlatAppearance.BorderSize = 0;
		}

		private void btnCreateUser_Click(object sender, EventArgs e)
		{
			try
			{
				userManager.AddUser(tbName.Text, tbEmail.Text, tbPassword.Text);

				tbName.Text = string.Empty;
				tbEmail.Text = string.Empty;
				tbPassword.Text = string.Empty;
			}
			catch (InvalidDataException ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btnSeeUsers_Click(object sender, EventArgs e)
		{
			var UsersList = new UsersList(this.userManager);
			UsersList.Show();
		}
	}
}
