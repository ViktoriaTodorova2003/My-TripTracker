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
		public AddUserUC()
		{
			InitializeComponent();
			btnCreateUser.FlatStyle = FlatStyle.Flat;
			btnCreateUser.FlatAppearance.BorderSize = 0;
		}

		private void btnCreateUser_Click(object sender, EventArgs e)
		{

		}
	}
}
