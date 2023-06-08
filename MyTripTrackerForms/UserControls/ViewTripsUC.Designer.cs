namespace MyTripTrackerForms.UserControls
{
	partial class ViewTripsUC
	{
		/// <summary> 
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary> 
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Component Designer generated code

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.lbUsers = new System.Windows.Forms.ListBox();
			this.lbTrips = new System.Windows.Forms.ListBox();
			this.SuspendLayout();
			// 
			// lbUsers
			// 
			this.lbUsers.FormattingEnabled = true;
			this.lbUsers.ItemHeight = 20;
			this.lbUsers.Location = new System.Drawing.Point(38, 32);
			this.lbUsers.Name = "lbUsers";
			this.lbUsers.Size = new System.Drawing.Size(208, 324);
			this.lbUsers.TabIndex = 0;
			this.lbUsers.Click += new System.EventHandler(this.lbUsers_Click);
			// 
			// lbTrips
			// 
			this.lbTrips.FormattingEnabled = true;
			this.lbTrips.ItemHeight = 20;
			this.lbTrips.Location = new System.Drawing.Point(276, 32);
			this.lbTrips.Name = "lbTrips";
			this.lbTrips.Size = new System.Drawing.Size(320, 324);
			this.lbTrips.TabIndex = 1;
			// 
			// ViewTripsUC
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.Controls.Add(this.lbTrips);
			this.Controls.Add(this.lbUsers);
			this.Name = "ViewTripsUC";
			this.Size = new System.Drawing.Size(630, 395);
			this.Load += new System.EventHandler(this.ViewTripsUC_Load);
			this.ResumeLayout(false);

		}

		#endregion

		private ListBox lbUsers;
		private ListBox lbTrips;
	}
}
