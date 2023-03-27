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
		ServiceValidator serviceValidator = new ServiceValidator();

		public AddUserUC(UserManager userManager)
		{
			InitializeComponent();
			this.userManager = userManager;

			btnCreateUser.FlatStyle = FlatStyle.Flat;
			btnCreateUser.FlatAppearance.BorderSize = 0;
		}

		private void btnCreateUser_Click(object sender, EventArgs e)
		{
			try
			{
				this.serviceValidator.ValidateFilledFields(tbName.Text);
				this.serviceValidator.ValidateFilledFields(tbEmail.Text);
				this.serviceValidator.ValidateFilledFields(tbPassword.Text);
				this.serviceValidator.ValidatePassword(tbPassword.Text);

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
	}
}
