namespace MyTripTrackerForms
{
	partial class EditUser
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
			this.lbUserInfo = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.tbName = new System.Windows.Forms.TextBox();
			this.tbPassword = new System.Windows.Forms.TextBox();
			this.btnUpdate = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lbUserInfo
			// 
			this.lbUserInfo.AutoSize = true;
			this.lbUserInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point);
			this.lbUserInfo.ForeColor = System.Drawing.Color.White;
			this.lbUserInfo.Location = new System.Drawing.Point(12, 9);
			this.lbUserInfo.Name = "lbUserInfo";
			this.lbUserInfo.Size = new System.Drawing.Size(49, 20);
			this.lbUserInfo.TabIndex = 0;
			this.lbUserInfo.Text = "label1";
			this.lbUserInfo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(47, 60);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(52, 20);
			this.label1.TabIndex = 1;
			this.label1.Text = "Name:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(47, 105);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(73, 20);
			this.label2.TabIndex = 2;
			this.label2.Text = "Password:";
			// 
			// tbName
			// 
			this.tbName.Location = new System.Drawing.Point(145, 53);
			this.tbName.Name = "tbName";
			this.tbName.Size = new System.Drawing.Size(205, 27);
			this.tbName.TabIndex = 3;
			// 
			// tbPassword
			// 
			this.tbPassword.Location = new System.Drawing.Point(145, 98);
			this.tbPassword.Name = "tbPassword";
			this.tbPassword.Size = new System.Drawing.Size(205, 27);
			this.tbPassword.TabIndex = 4;
			// 
			// btnUpdate
			// 
			this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(171)))), ((int)(((byte)(162)))));
			this.btnUpdate.ForeColor = System.Drawing.Color.White;
			this.btnUpdate.Location = new System.Drawing.Point(47, 142);
			this.btnUpdate.Name = "btnUpdate";
			this.btnUpdate.Size = new System.Drawing.Size(303, 29);
			this.btnUpdate.TabIndex = 5;
			this.btnUpdate.Text = "Update User";
			this.btnUpdate.UseVisualStyleBackColor = false;
			this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
			// 
			// EditUser
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.ClientSize = new System.Drawing.Size(400, 208);
			this.Controls.Add(this.btnUpdate);
			this.Controls.Add(this.tbPassword);
			this.Controls.Add(this.tbName);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.lbUserInfo);
			this.Name = "EditUser";
			this.Text = "EditUser";
			this.Load += new System.EventHandler(this.EditUser_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private Label lbUserInfo;
		private Label label1;
		private Label label2;
		private TextBox tbName;
		private TextBox tbPassword;
		private Button btnUpdate;
	}
}