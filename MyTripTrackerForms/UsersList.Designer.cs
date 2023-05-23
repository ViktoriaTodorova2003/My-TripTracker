namespace MyTripTrackerForms
{
	partial class UsersList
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

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.lbUsersList = new System.Windows.Forms.ListBox();
			this.SuspendLayout();
			// 
			// lbUsersList
			// 
			this.lbUsersList.FormattingEnabled = true;
			this.lbUsersList.ItemHeight = 20;
			this.lbUsersList.Location = new System.Drawing.Point(12, 32);
			this.lbUsersList.Name = "lbUsersList";
			this.lbUsersList.Size = new System.Drawing.Size(256, 404);
			this.lbUsersList.TabIndex = 0;
			// 
			// UsersList
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.ClientSize = new System.Drawing.Size(280, 450);
			this.Controls.Add(this.lbUsersList);
			this.Name = "UsersList";
			this.Text = "UsersList";
			this.Load += new System.EventHandler(this.UsersList_Load);
			this.ResumeLayout(false);

		}

		#endregion

		private ListBox lbUsersList;
	}
}