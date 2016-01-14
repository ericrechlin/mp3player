namespace MP3Player
{
	partial class FrmLibraryMaint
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
			this.m_txtPath = new System.Windows.Forms.TextBox();
			this.m_btnAddToLibrary = new System.Windows.Forms.Button();
			this.m_lblDragAndDrop = new System.Windows.Forms.Label();
			this.m_btnDeleteAll = new System.Windows.Forms.Button();
			this.m_grpAdd = new System.Windows.Forms.GroupBox();
			this.m_lbxPaths = new System.Windows.Forms.ListBox();
			this.m_btnRefreshHighlighted = new System.Windows.Forms.Button();
			this.m_btnReloadHighlighted = new System.Windows.Forms.Button();
			this.m_btnRemoveHighlighted = new System.Windows.Forms.Button();
			this.m_btnPathPick = new System.Windows.Forms.Button();
			this.m_grpRemove = new System.Windows.Forms.GroupBox();
			this.m_btnDeleteResults = new System.Windows.Forms.Button();
			this.m_grpRefresh = new System.Windows.Forms.GroupBox();
			this.m_btnRefreshTags = new System.Windows.Forms.Button();
			this.m_btnRefreshLibrary = new System.Windows.Forms.Button();
			this.m_btnReloadLibrary = new System.Windows.Forms.Button();
			this.m_gbxResetPlayCounts = new System.Windows.Forms.GroupBox();
			this.m_btnResetPlayCounts = new System.Windows.Forms.Button();
			this.m_pbProgress = new System.Windows.Forms.ProgressBar();
			this.m_grpAdd.SuspendLayout();
			this.m_grpRemove.SuspendLayout();
			this.m_grpRefresh.SuspendLayout();
			this.m_gbxResetPlayCounts.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_txtPath
			// 
			this.m_txtPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtPath.Location = new System.Drawing.Point(6, 94);
			this.m_txtPath.Name = "m_txtPath";
			this.m_txtPath.Size = new System.Drawing.Size(260, 20);
			this.m_txtPath.TabIndex = 1;
			// 
			// m_btnAddToLibrary
			// 
			this.m_btnAddToLibrary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnAddToLibrary.Location = new System.Drawing.Point(306, 94);
			this.m_btnAddToLibrary.Name = "m_btnAddToLibrary";
			this.m_btnAddToLibrary.Size = new System.Drawing.Size(87, 20);
			this.m_btnAddToLibrary.TabIndex = 3;
			this.m_btnAddToLibrary.Text = "Add To Library";
			this.m_btnAddToLibrary.UseVisualStyleBackColor = true;
			this.m_btnAddToLibrary.Click += new System.EventHandler(this.m_btnAddToLibrary_Click);
			// 
			// m_lblDragAndDrop
			// 
			this.m_lblDragAndDrop.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
			this.m_lblDragAndDrop.AutoEllipsis = true;
			this.m_lblDragAndDrop.Location = new System.Drawing.Point(15, 336);
			this.m_lblDragAndDrop.Name = "m_lblDragAndDrop";
			this.m_lblDragAndDrop.Size = new System.Drawing.Size(393, 19);
			this.m_lblDragAndDrop.TabIndex = 4;
			this.m_lblDragAndDrop.Text = "Drag and drop files here to add them to the library";
			this.m_lblDragAndDrop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.m_lblDragAndDrop.Click += new System.EventHandler(this.m_lblDragAndDrop_Click);
			// 
			// m_btnDeleteAll
			// 
			this.m_btnDeleteAll.Location = new System.Drawing.Point(6, 19);
			this.m_btnDeleteAll.Name = "m_btnDeleteAll";
			this.m_btnDeleteAll.Size = new System.Drawing.Size(125, 23);
			this.m_btnDeleteAll.TabIndex = 0;
			this.m_btnDeleteAll.Text = "Delete Entire Library";
			this.m_btnDeleteAll.UseVisualStyleBackColor = true;
			this.m_btnDeleteAll.Click += new System.EventHandler(this.m_btnDeleteAll_Click);
			// 
			// m_grpAdd
			// 
			this.m_grpAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
						| System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_grpAdd.Controls.Add(this.m_lbxPaths);
			this.m_grpAdd.Controls.Add(this.m_btnRefreshHighlighted);
			this.m_grpAdd.Controls.Add(this.m_btnReloadHighlighted);
			this.m_grpAdd.Controls.Add(this.m_btnRemoveHighlighted);
			this.m_grpAdd.Controls.Add(this.m_btnPathPick);
			this.m_grpAdd.Controls.Add(this.m_txtPath);
			this.m_grpAdd.Controls.Add(this.m_btnAddToLibrary);
			this.m_grpAdd.Location = new System.Drawing.Point(9, 12);
			this.m_grpAdd.Name = "m_grpAdd";
			this.m_grpAdd.Size = new System.Drawing.Size(399, 149);
			this.m_grpAdd.TabIndex = 0;
			this.m_grpAdd.TabStop = false;
			this.m_grpAdd.Text = "Add To Library From Path";
			// 
			// m_lbxPaths
			// 
			this.m_lbxPaths.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_lbxPaths.FormattingEnabled = true;
			this.m_lbxPaths.Location = new System.Drawing.Point(6, 19);
			this.m_lbxPaths.Name = "m_lbxPaths";
			this.m_lbxPaths.Size = new System.Drawing.Size(387, 69);
			this.m_lbxPaths.TabIndex = 0;
			// 
			// m_btnRefreshHighlighted
			// 
			this.m_btnRefreshHighlighted.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnRefreshHighlighted.Location = new System.Drawing.Point(137, 120);
			this.m_btnRefreshHighlighted.Name = "m_btnRefreshHighlighted";
			this.m_btnRefreshHighlighted.Size = new System.Drawing.Size(125, 23);
			this.m_btnRefreshHighlighted.TabIndex = 5;
			this.m_btnRefreshHighlighted.Text = "Refresh Highlighted";
			this.m_btnRefreshHighlighted.UseVisualStyleBackColor = true;
			this.m_btnRefreshHighlighted.Click += new System.EventHandler(this.m_btnRefreshHighlighted_Click);
			// 
			// m_btnReloadHighlighted
			// 
			this.m_btnReloadHighlighted.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnReloadHighlighted.Location = new System.Drawing.Point(6, 120);
			this.m_btnReloadHighlighted.Name = "m_btnReloadHighlighted";
			this.m_btnReloadHighlighted.Size = new System.Drawing.Size(125, 23);
			this.m_btnReloadHighlighted.TabIndex = 5;
			this.m_btnReloadHighlighted.Text = "Reload Highlighted";
			this.m_btnReloadHighlighted.UseVisualStyleBackColor = true;
			this.m_btnReloadHighlighted.Click += new System.EventHandler(this.m_btnReloadHighlighted_Click);
			// 
			// m_btnRemoveHighlighted
			// 
			this.m_btnRemoveHighlighted.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnRemoveHighlighted.Location = new System.Drawing.Point(268, 120);
			this.m_btnRemoveHighlighted.Name = "m_btnRemoveHighlighted";
			this.m_btnRemoveHighlighted.Size = new System.Drawing.Size(125, 23);
			this.m_btnRemoveHighlighted.TabIndex = 4;
			this.m_btnRemoveHighlighted.Text = "Remove Highlighted";
			this.m_btnRemoveHighlighted.UseVisualStyleBackColor = true;
			this.m_btnRemoveHighlighted.Click += new System.EventHandler(this.m_btnRemoveHighlighted_Click);
			// 
			// m_btnPathPick
			// 
			this.m_btnPathPick.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnPathPick.Location = new System.Drawing.Point(272, 94);
			this.m_btnPathPick.Name = "m_btnPathPick";
			this.m_btnPathPick.Size = new System.Drawing.Size(28, 20);
			this.m_btnPathPick.TabIndex = 2;
			this.m_btnPathPick.Text = "...";
			this.m_btnPathPick.UseVisualStyleBackColor = true;
			this.m_btnPathPick.Click += new System.EventHandler(this.m_btnPathPick_Click);
			// 
			// m_grpRemove
			// 
			this.m_grpRemove.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
						| System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_grpRemove.Controls.Add(this.m_btnDeleteResults);
			this.m_grpRemove.Controls.Add(this.m_btnDeleteAll);
			this.m_grpRemove.Location = new System.Drawing.Point(9, 167);
			this.m_grpRemove.Name = "m_grpRemove";
			this.m_grpRemove.Size = new System.Drawing.Size(399, 48);
			this.m_grpRemove.TabIndex = 1;
			this.m_grpRemove.TabStop = false;
			this.m_grpRemove.Text = "Remove From Library";
			// 
			// m_btnDeleteResults
			// 
			this.m_btnDeleteResults.Location = new System.Drawing.Point(137, 19);
			this.m_btnDeleteResults.Name = "m_btnDeleteResults";
			this.m_btnDeleteResults.Size = new System.Drawing.Size(125, 23);
			this.m_btnDeleteResults.TabIndex = 1;
			this.m_btnDeleteResults.Text = "Delete Current Results";
			this.m_btnDeleteResults.UseVisualStyleBackColor = true;
			this.m_btnDeleteResults.Click += new System.EventHandler(this.m_btnDeleteResults_Click);
			// 
			// m_grpRefresh
			// 
			this.m_grpRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_grpRefresh.Controls.Add(this.m_btnRefreshTags);
			this.m_grpRefresh.Controls.Add(this.m_btnRefreshLibrary);
			this.m_grpRefresh.Controls.Add(this.m_btnReloadLibrary);
			this.m_grpRefresh.Location = new System.Drawing.Point(9, 221);
			this.m_grpRefresh.Name = "m_grpRefresh";
			this.m_grpRefresh.Size = new System.Drawing.Size(399, 48);
			this.m_grpRefresh.TabIndex = 2;
			this.m_grpRefresh.TabStop = false;
			this.m_grpRefresh.Text = "Refresh Library";
			// 
			// m_btnRefreshTags
			// 
			this.m_btnRefreshTags.Location = new System.Drawing.Point(268, 19);
			this.m_btnRefreshTags.Name = "m_btnRefreshTags";
			this.m_btnRefreshTags.Size = new System.Drawing.Size(125, 23);
			this.m_btnRefreshTags.TabIndex = 1;
			this.m_btnRefreshTags.Text = "Refresh Only Tags";
			this.m_btnRefreshTags.UseVisualStyleBackColor = true;
			this.m_btnRefreshTags.Click += new System.EventHandler(this.m_btnRefreshTags_Click);
			// 
			// m_btnRefreshLibrary
			// 
			this.m_btnRefreshLibrary.Location = new System.Drawing.Point(137, 19);
			this.m_btnRefreshLibrary.Name = "m_btnRefreshLibrary";
			this.m_btnRefreshLibrary.Size = new System.Drawing.Size(125, 23);
			this.m_btnRefreshLibrary.TabIndex = 0;
			this.m_btnRefreshLibrary.Text = "Refresh Entire Library";
			this.m_btnRefreshLibrary.UseVisualStyleBackColor = true;
			this.m_btnRefreshLibrary.Click += new System.EventHandler(this.m_btnRefreshLibrary_Click);
			// 
			// m_btnReloadLibrary
			// 
			this.m_btnReloadLibrary.Location = new System.Drawing.Point(6, 19);
			this.m_btnReloadLibrary.Name = "m_btnReloadLibrary";
			this.m_btnReloadLibrary.Size = new System.Drawing.Size(125, 23);
			this.m_btnReloadLibrary.TabIndex = 0;
			this.m_btnReloadLibrary.Text = "Reload Entire Library";
			this.m_btnReloadLibrary.UseVisualStyleBackColor = true;
			this.m_btnReloadLibrary.Click += new System.EventHandler(this.m_btnReloadLibrary_Click);
			// 
			// m_gbxResetPlayCounts
			// 
			this.m_gbxResetPlayCounts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_gbxResetPlayCounts.Controls.Add(this.m_btnResetPlayCounts);
			this.m_gbxResetPlayCounts.Location = new System.Drawing.Point(9, 275);
			this.m_gbxResetPlayCounts.Name = "m_gbxResetPlayCounts";
			this.m_gbxResetPlayCounts.Size = new System.Drawing.Size(399, 48);
			this.m_gbxResetPlayCounts.TabIndex = 3;
			this.m_gbxResetPlayCounts.TabStop = false;
			this.m_gbxResetPlayCounts.Text = "Reset Play Counts";
			// 
			// m_btnResetPlayCounts
			// 
			this.m_btnResetPlayCounts.Location = new System.Drawing.Point(6, 19);
			this.m_btnResetPlayCounts.Name = "m_btnResetPlayCounts";
			this.m_btnResetPlayCounts.Size = new System.Drawing.Size(125, 23);
			this.m_btnResetPlayCounts.TabIndex = 0;
			this.m_btnResetPlayCounts.Text = "Reset Play Counts";
			this.m_btnResetPlayCounts.UseVisualStyleBackColor = true;
			this.m_btnResetPlayCounts.Click += new System.EventHandler(this.m_btnResetPlayCounts_Click);
			// 
			// m_pbProgress
			// 
			this.m_pbProgress.Location = new System.Drawing.Point(15, 362);
			this.m_pbProgress.Name = "m_pbProgress";
			this.m_pbProgress.Size = new System.Drawing.Size(393, 23);
			this.m_pbProgress.TabIndex = 5;
			// 
			// FrmLibraryMaint
			// 
			this.AllowDrop = true;
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.ClientSize = new System.Drawing.Size(420, 393);
			this.Controls.Add(this.m_pbProgress);
			this.Controls.Add(this.m_gbxResetPlayCounts);
			this.Controls.Add(this.m_grpRefresh);
			this.Controls.Add(this.m_grpRemove);
			this.Controls.Add(this.m_grpAdd);
			this.Controls.Add(this.m_lblDragAndDrop);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "FrmLibraryMaint";
			this.Text = "Media Library Maintenance";
			this.DragDrop += new System.Windows.Forms.DragEventHandler(this.FrmLibraryMaint_DragDrop);
			this.DragEnter += new System.Windows.Forms.DragEventHandler(this.FrmLibraryMaint_DragEnter);
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmLibraryMaint_FormClosing);
			this.m_grpAdd.ResumeLayout(false);
			this.m_grpAdd.PerformLayout();
			this.m_grpRemove.ResumeLayout(false);
			this.m_grpRefresh.ResumeLayout(false);
			this.m_gbxResetPlayCounts.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TextBox m_txtPath;
		private System.Windows.Forms.Button m_btnAddToLibrary;
		private System.Windows.Forms.Label m_lblDragAndDrop;
		private System.Windows.Forms.Button m_btnDeleteAll;
		private System.Windows.Forms.GroupBox m_grpAdd;
		private System.Windows.Forms.Button m_btnPathPick;
		private System.Windows.Forms.GroupBox m_grpRemove;
		private System.Windows.Forms.Button m_btnDeleteResults;
		private System.Windows.Forms.GroupBox m_grpRefresh;
		private System.Windows.Forms.Button m_btnRefreshTags;
		private System.Windows.Forms.Button m_btnReloadLibrary;
		private System.Windows.Forms.ListBox m_lbxPaths;
		private System.Windows.Forms.Button m_btnReloadHighlighted;
		private System.Windows.Forms.Button m_btnRemoveHighlighted;
		private System.Windows.Forms.GroupBox m_gbxResetPlayCounts;
		private System.Windows.Forms.Button m_btnResetPlayCounts;
		private System.Windows.Forms.Button m_btnRefreshHighlighted;
		private System.Windows.Forms.Button m_btnRefreshLibrary;
		private System.Windows.Forms.ProgressBar m_pbProgress;
	}
}