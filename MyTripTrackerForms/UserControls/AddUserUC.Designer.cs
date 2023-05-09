namespace MyTripTrackerForms.UserControls
{
	partial class AddUserUC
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
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.tbName = new System.Windows.Forms.TextBox();
			this.tbPassword = new System.Windows.Forms.TextBox();
			this.tbEmail = new System.Windows.Forms.TextBox();
			this.btnCreateUser = new System.Windows.Forms.Button();
			this.btnSeeUsers = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(166, 74);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(52, 20);
			this.label1.TabIndex = 0;
			this.label1.Text = "Name:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(166, 200);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(49, 20);
			this.label2.TabIndex = 1;
			this.label2.Text = "Email:";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(166, 135);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(73, 20);
			this.label4.TabIndex = 3;
			this.label4.Text = "Password:";
			// 
			// tbName
			// 
			this.tbName.Location = new System.Drawing.Point(275, 72);
			this.tbName.Name = "tbName";
			this.tbName.Size = new System.Drawing.Size(187, 27);
			this.tbName.TabIndex = 4;
			// 
			// tbPassword
			// 
			this.tbPassword.Location = new System.Drawing.Point(275, 132);
			this.tbPassword.Name = "tbPassword";
			this.tbPassword.Size = new System.Drawing.Size(187, 27);
			this.tbPassword.TabIndex = 5;
			// 
			// tbEmail
			// 
			this.tbEmail.Location = new System.Drawing.Point(275, 193);
			this.tbEmail.Name = "tbEmail";
			this.tbEmail.Size = new System.Drawing.Size(187, 27);
			this.tbEmail.TabIndex = 6;
			// 
			// btnCreateUser
			// 
			this.btnCreateUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(171)))), ((int)(((byte)(162)))));
			this.btnCreateUser.ForeColor = System.Drawing.Color.White;
			this.btnCreateUser.Location = new System.Drawing.Point(166, 262);
			this.btnCreateUser.Name = "btnCreateUser";
			this.btnCreateUser.Size = new System.Drawing.Size(296, 29);
			this.btnCreateUser.TabIndex = 7;
			this.btnCreateUser.Text = "Create User";
			this.btnCreateUser.UseVisualStyleBackColor = false;
			this.btnCreateUser.Click += new System.EventHandler(this.btnCreateUser_Click);
			// 
			// btnSeeUsers
			// 
			this.btnSeeUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnSeeUsers.ForeColor = System.Drawing.Color.Silver;
			this.btnSeeUsers.Location = new System.Drawing.Point(533, 3);
			this.btnSeeUsers.Name = "btnSeeUsers";
			this.btnSeeUsers.Size = new System.Drawing.Size(94, 29);
			this.btnSeeUsers.TabIndex = 8;
			this.btnSeeUsers.Text = "See Users";
			this.btnSeeUsers.UseVisualStyleBackColor = false;
			this.btnSeeUsers.Click += new System.EventHandler(this.btnSeeUsers_Click);
			// 
			// AddUserUC
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.Controls.Add(this.btnSeeUsers);
			this.Controls.Add(this.btnCreateUser);
			this.Controls.Add(this.tbEmail);
			this.Controls.Add(this.tbPassword);
			this.Controls.Add(this.tbName);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "AddUserUC";
			this.Size = new System.Drawing.Size(630, 395);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private Label label1;
		private Label label2;
		private Label label4;
		private TextBox tbName;
		private TextBox tbPassword;
		private TextBox tbEmail;
		private Button btnCreateUser;
		private Button btnSeeUsers;
	}
}
