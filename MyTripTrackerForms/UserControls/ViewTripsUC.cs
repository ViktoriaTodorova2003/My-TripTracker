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
using DatabaseLibrary.Models;

namespace MyTripTrackerForms.UserControls
{
	public partial class ViewTripsUC : UserControl
	{
		UserManager userManager;
		TripManager tripManager;
		ServiceValidator serviceValidator = new ServiceValidator();
		public ViewTripsUC(UserManager userManager, TripManager tripManager)
		{
			InitializeComponent();
			this.userManager = userManager;
			this.tripManager = tripManager;
			
		}

		private void ViewTripsUC_Load(object sender, EventArgs e)
		{
			List<User> allUsers = userManager.GetUsers();
			lbUsers.Items.Clear();
			foreach (User u in allUsers)
			{
				lbUsers.Items.Add($"({u.Id}) {u.Email}");
			}
		}

		private void lbUsers_Click(object sender, EventArgs e)
		{
			List<User> allUsers = userManager.GetUsers();
			User? selected = new User();

			lbTrips.Items.Clear();
			foreach (User u in allUsers)
			{
				if ($"({u.Id}) {u.Email}" == lbUsers.SelectedItem.ToString())
				{
					selected = u;
				}
			}
			List<Trip>? userTrips = tripManager.GetUserTripsNoLandmarks((int)selected.Id);
			if (userTrips.Count == 0)
			{
				MessageBox.Show("This user has no trips");
			}
			else
			{
				foreach (Trip t in userTrips)
				{
					lbTrips.Items.Add($"({t.Id}) {t.Destination}");
				}
			}
		}
	}
}
