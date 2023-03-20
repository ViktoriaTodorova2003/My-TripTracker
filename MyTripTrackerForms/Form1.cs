using System.Windows.Forms;
using MyTripTrackerForms.UserControls;

namespace MyTripTrackerForms
{
	public partial class AdminMain : Form
	{
		public AdminMain()
		{
			InitializeComponent();
			btnAddUser.FlatStyle = FlatStyle.Flat;
			btnAddUser.FlatAppearance.BorderSize = 0;

		}

		private void btnAddUser_Click(object sender, EventArgs e)
		{
			panel1.Controls.Clear();
			var uc = new AddUserUC() { Dock = DockStyle.Fill };
			panel1.Controls.Add(uc);
		}
	}
}