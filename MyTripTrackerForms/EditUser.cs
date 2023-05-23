using MyTripTrackerForms.UserControls;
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

namespace MyTripTrackerForms
{
	public partial class EditUser : Form
	{
		UserManager userManager;
		ViewUsersUC uc;
		public EditUser(UserManager userManager, ViewUsersUC uc)
		{
			InitializeComponent();
			this.userManager = userManager;

			btnUpdate.FlatStyle = FlatStyle.Flat;
			btnUpdate.FlatAppearance.BorderSize = 0;
			this.uc = uc;
		}

		private void EditUser_Load(object sender, EventArgs e)
		{
			lbUserInfo.Text = $"({userManager.GetSelectedUser().Id}) {userManager.GetSelectedUser().Email}";
			tbName.Text = userManager.GetSelectedUser().Name;
			tbPassword.Text = string.Empty;
			/*tbPassword.Text = userManager.GetSelectedUser().Password;*/
		}

		private void btnUpdate_Click(object sender, EventArgs e)
		{
			try
			{
				userManager.EditUser(tbName.Text, tbPassword.Text);
				uc.Refresh();
				this.Close();
				MessageBox.Show("User details were updated succesfully!");
			}
			catch (InvalidDataException ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
	}
}
