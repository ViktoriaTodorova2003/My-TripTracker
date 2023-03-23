namespace MyTripTrackerForms.UserControls
{
	partial class ViewUsersUC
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
			this.tbSearchBar = new System.Windows.Forms.TextBox();
			this.btnSearch = new System.Windows.Forms.Button();
			this.btnShowAll = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnEdit = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lbUsers
			// 
			this.lbUsers.FormattingEnabled = true;
			this.lbUsers.ItemHeight = 20;
			this.lbUsers.Location = new System.Drawing.Point(41, 105);
			this.lbUsers.Name = "lbUsers";
			this.lbUsers.Size = new System.Drawing.Size(536, 204);
			this.lbUsers.TabIndex = 0;
			// 
			// tbSearchBar
			// 
			this.tbSearchBar.Location = new System.Drawing.Point(41, 68);
			this.tbSearchBar.Name = "tbSearchBar";
			this.tbSearchBar.Size = new System.Drawing.Size(477, 27);
			this.tbSearchBar.TabIndex = 1;
			// 
			// btnSearch
			// 
			this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(171)))), ((int)(((byte)(162)))));
			this.btnSearch.ForeColor = System.Drawing.Color.White;
			this.btnSearch.Location = new System.Drawing.Point(524, 68);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new System.Drawing.Size(53, 27);
			this.btnSearch.TabIndex = 2;
			this.btnSearch.Text = "🔍";
			this.btnSearch.UseVisualStyleBackColor = false;
			this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
			// 
			// btnShowAll
			// 
			this.btnShowAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(42)))));
			this.btnShowAll.ForeColor = System.Drawing.Color.White;
			this.btnShowAll.Location = new System.Drawing.Point(39, 23);
			this.btnShowAll.Name = "btnShowAll";
			this.btnShowAll.Size = new System.Drawing.Size(538, 29);
			this.btnShowAll.TabIndex = 3;
			this.btnShowAll.Text = "Show All Users";
			this.btnShowAll.UseVisualStyleBackColor = false;
			this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
			// 
			// btnDelete
			// 
			this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(42)))));
			this.btnDelete.ForeColor = System.Drawing.Color.White;
			this.btnDelete.Location = new System.Drawing.Point(41, 326);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(262, 40);
			this.btnDelete.TabIndex = 4;
			this.btnDelete.Text = "Delete Selected User";
			this.btnDelete.UseVisualStyleBackColor = false;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// btnEdit
			// 
			this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(42)))));
			this.btnEdit.ForeColor = System.Drawing.Color.White;
			this.btnEdit.Location = new System.Drawing.Point(320, 326);
			this.btnEdit.Name = "btnEdit";
			this.btnEdit.Size = new System.Drawing.Size(257, 40);
			this.btnEdit.TabIndex = 5;
			this.btnEdit.Text = "Edit Selected User";
			this.btnEdit.UseVisualStyleBackColor = false;
			this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
			// 
			// ViewUsersUC
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.Controls.Add(this.btnEdit);
			this.Controls.Add(this.btnDelete);
			this.Controls.Add(this.btnShowAll);
			this.Controls.Add(this.btnSearch);
			this.Controls.Add(this.tbSearchBar);
			this.Controls.Add(this.lbUsers);
			this.Name = "ViewUsersUC";
			this.Size = new System.Drawing.Size(630, 395);
			this.Load += new System.EventHandler(this.ViewUsersUC_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private ListBox lbUsers;
		private TextBox tbSearchBar;
		private Button btnSearch;
		private Button btnShowAll;
		private Button btnDelete;
		private Button btnEdit;
	}
}
