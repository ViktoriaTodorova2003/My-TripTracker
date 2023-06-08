namespace MyTripTrackerForms
{
	partial class AdminMain
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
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

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.logoBar = new System.Windows.Forms.Panel();
			this.panel2 = new System.Windows.Forms.Panel();
			this.btnViewUsers = new System.Windows.Forms.Button();
			this.btnAddUser = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.btnViewTrips = new System.Windows.Forms.Button();
			this.panel2.SuspendLayout();
			this.SuspendLayout();
			// 
			// logoBar
			// 
			this.logoBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(171)))), ((int)(((byte)(162)))));
			this.logoBar.Location = new System.Drawing.Point(-1, 0);
			this.logoBar.Name = "logoBar";
			this.logoBar.Size = new System.Drawing.Size(804, 57);
			this.logoBar.TabIndex = 0;
			// 
			// panel2
			// 
			this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(42)))));
			this.panel2.Controls.Add(this.btnViewTrips);
			this.panel2.Controls.Add(this.btnViewUsers);
			this.panel2.Controls.Add(this.btnAddUser);
			this.panel2.Location = new System.Drawing.Point(-1, 57);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(175, 395);
			this.panel2.TabIndex = 1;
			// 
			// btnViewUsers
			// 
			this.btnViewUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(42)))));
			this.btnViewUsers.ForeColor = System.Drawing.Color.White;
			this.btnViewUsers.Location = new System.Drawing.Point(-2, 48);
			this.btnViewUsers.Name = "btnViewUsers";
			this.btnViewUsers.Size = new System.Drawing.Size(177, 53);
			this.btnViewUsers.TabIndex = 1;
			this.btnViewUsers.Text = "View Users";
			this.btnViewUsers.UseVisualStyleBackColor = false;
			this.btnViewUsers.Click += new System.EventHandler(this.btnViewUsers_Click);
			// 
			// btnAddUser
			// 
			this.btnAddUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(42)))));
			this.btnAddUser.ForeColor = System.Drawing.Color.White;
			this.btnAddUser.Location = new System.Drawing.Point(-2, 0);
			this.btnAddUser.Name = "btnAddUser";
			this.btnAddUser.Size = new System.Drawing.Size(177, 53);
			this.btnAddUser.TabIndex = 0;
			this.btnAddUser.Text = "Add User";
			this.btnAddUser.UseVisualStyleBackColor = false;
			this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.panel1.Location = new System.Drawing.Point(173, 57);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(630, 395);
			this.panel1.TabIndex = 2;
			// 
			// btnViewTrips
			// 
			this.btnViewTrips.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(42)))));
			this.btnViewTrips.ForeColor = System.Drawing.Color.White;
			this.btnViewTrips.Location = new System.Drawing.Point(-2, 97);
			this.btnViewTrips.Name = "btnViewTrips";
			this.btnViewTrips.Size = new System.Drawing.Size(177, 53);
			this.btnViewTrips.TabIndex = 2;
			this.btnViewTrips.Text = "View Trips";
			this.btnViewTrips.UseVisualStyleBackColor = false;
			this.btnViewTrips.Click += new System.EventHandler(this.button1_Click);
			// 
			// AdminMain
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.panel2);
			this.Controls.Add(this.logoBar);
			this.Name = "AdminMain";
			this.Text = "AdminMain";
			this.panel2.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private Panel logoBar;
		private Panel panel2;
		private Button btnAddUser;
		private Panel panel1;
		private Button btnViewUsers;
		private Button btnViewTrips;
	}
}