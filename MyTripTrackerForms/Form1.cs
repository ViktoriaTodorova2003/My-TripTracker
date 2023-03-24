using System.Windows.Forms;
using MyTripTrackerForms.UserControls;
using MyTripTrackerLibrary.Service;
using MyTripTrackerLibrary.Storage;
using MyTripTrackerLibrary.Interfaces;

namespace MyTripTrackerForms
{
	public partial class AdminMain : Form
	{
		IStorageManager databaseManger;
		UserManager userManager;

		public AdminMain()
		{
			InitializeComponent();
			this.databaseManger = new DatabaseManager();
			this.userManager = new UserManager(this.databaseManger);

			btnAddUser.FlatStyle = FlatStyle.Flat;
			btnAddUser.FlatAppearance.BorderSize = 0;

			btnViewUsers.FlatStyle = FlatStyle.Flat;
			btnViewUsers.FlatAppearance.BorderSize = 0;

		}

		private void btnAddUser_Click(object sender, EventArgs e)
		{
			panel1.Controls.Clear();
			var uc = new AddUserUC(this.userManager) { Dock = DockStyle.Fill };
			panel1.Controls.Add(uc);
		}

		private void btnViewUsers_Click(object sender, EventArgs e)
		{
			panel1.Controls.Clear();
			var uc = new ViewUsersUC(this.userManager) { Dock = DockStyle.Fill };
			panel1.Controls.Add(uc);
		}
	}
}