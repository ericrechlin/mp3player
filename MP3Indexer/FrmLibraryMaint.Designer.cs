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
			this.m_btnPathPick = new System.Windows.Forms.Button();
			this.m_rbnRefreshPathFiles = new System.Windows.Forms.RadioButton();
			this.m_rbnRefreshPathTags = new System.Windows.Forms.RadioButton();
			this.m_btnRefreshPaths = new System.Windows.Forms.Button();
			this.m_rbnRefreshPathAudio = new System.Windows.Forms.RadioButton();
			this.m_btnRemovePaths = new System.Windows.Forms.Button();
			this.m_grpRemove = new System.Windows.Forms.GroupBox();
			this.m_btnDeleteResults = new System.Windows.Forms.Button();
			this.m_grpRefresh = new System.Windows.Forms.GroupBox();
			this.m_pnlRefreshPaths = new System.Windows.Forms.Panel();
			this.m_pnlRefreshLibrary = new System.Windows.Forms.Panel();
			this.m_btnRefresh = new System.Windows.Forms.Button();
			this.m_rbnRefreshFiles = new System.Windows.Forms.RadioButton();
			this.m_rbnRefreshAudio = new System.Windows.Forms.RadioButton();
			this.m_rbnRefreshTags = new System.Windows.Forms.RadioButton();
			this.m_gbxLibraryTools = new System.Windows.Forms.GroupBox();
			this.m_btnOptimize = new System.Windows.Forms.Button();
			this.m_btnResetPlayCounts = new System.Windows.Forms.Button();
			this.m_pbProgress = new System.Windows.Forms.ProgressBar();
			this.m_grpPaths = new System.Windows.Forms.GroupBox();
			this.m_grpAdd.SuspendLayout();
			this.m_grpRemove.SuspendLayout();
			this.m_grpRefresh.SuspendLayout();
			this.m_pnlRefreshPaths.SuspendLayout();
			this.m_pnlRefreshLibrary.SuspendLayout();
			this.m_gbxLibraryTools.SuspendLayout();
			this.m_grpPaths.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_txtPath
			// 
			this.m_txtPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtPath.Location = new System.Drawing.Point(6, 19);
			this.m_txtPath.Name = "m_txtPath";
			this.m_txtPath.Size = new System.Drawing.Size(260, 20);
			this.m_txtPath.TabIndex = 1;
			// 
			// m_btnAddToLibrary
			// 
			this.m_btnAddToLibrary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnAddToLibrary.Location = new System.Drawing.Point(306, 19);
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
			this.m_lblDragAndDrop.Location = new System.Drawing.Point(15, 361);
			this.m_lblDragAndDrop.Name = "m_lblDragAndDrop";
			this.m_lblDragAndDrop.Size = new System.Drawing.Size(393, 19);
			this.m_lblDragAndDrop.TabIndex = 5;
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
			this.m_grpAdd.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_grpAdd.Controls.Add(this.m_btnPathPick);
			this.m_grpAdd.Controls.Add(this.m_txtPath);
			this.m_grpAdd.Controls.Add(this.m_btnAddToLibrary);
			this.m_grpAdd.Location = new System.Drawing.Point(9, 109);
			this.m_grpAdd.Name = "m_grpAdd";
			this.m_grpAdd.Size = new System.Drawing.Size(399, 47);
			this.m_grpAdd.TabIndex = 1;
			this.m_grpAdd.TabStop = false;
			this.m_grpAdd.Text = "Add To Library";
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
			// m_btnPathPick
			// 
			this.m_btnPathPick.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnPathPick.Location = new System.Drawing.Point(272, 19);
			this.m_btnPathPick.Name = "m_btnPathPick";
			this.m_btnPathPick.Size = new System.Drawing.Size(28, 20);
			this.m_btnPathPick.TabIndex = 2;
			this.m_btnPathPick.Text = "...";
			this.m_btnPathPick.UseVisualStyleBackColor = true;
			this.m_btnPathPick.Click += new System.EventHandler(this.m_btnPathPick_Click);
			// 
			// m_rbnRefreshPathFiles
			// 
			this.m_rbnRefreshPathFiles.AutoSize = true;
			this.m_rbnRefreshPathFiles.Location = new System.Drawing.Point(316, 7);
			this.m_rbnRefreshPathFiles.Name = "m_rbnRefreshPathFiles";
			this.m_rbnRefreshPathFiles.Size = new System.Drawing.Size(72, 17);
			this.m_rbnRefreshPathFiles.TabIndex = 3;
			this.m_rbnRefreshPathFiles.Text = "Files (fast)";
			this.m_rbnRefreshPathFiles.UseVisualStyleBackColor = true;
			// 
			// m_rbnRefreshPathTags
			// 
			this.m_rbnRefreshPathTags.AutoSize = true;
			this.m_rbnRefreshPathTags.Checked = true;
			this.m_rbnRefreshPathTags.Location = new System.Drawing.Point(218, 7);
			this.m_rbnRefreshPathTags.Name = "m_rbnRefreshPathTags";
			this.m_rbnRefreshPathTags.Size = new System.Drawing.Size(94, 17);
			this.m_rbnRefreshPathTags.TabIndex = 2;
			this.m_rbnRefreshPathTags.TabStop = true;
			this.m_rbnRefreshPathTags.Text = "Tags (medium)";
			this.m_rbnRefreshPathTags.UseVisualStyleBackColor = true;
			// 
			// m_btnRefreshPaths
			// 
			this.m_btnRefreshPaths.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnRefreshPaths.Location = new System.Drawing.Point(2, 4);
			this.m_btnRefreshPaths.Name = "m_btnRefreshPaths";
			this.m_btnRefreshPaths.Size = new System.Drawing.Size(125, 23);
			this.m_btnRefreshPaths.TabIndex = 0;
			this.m_btnRefreshPaths.Text = "Refresh Path(s)";
			this.m_btnRefreshPaths.UseVisualStyleBackColor = true;
			this.m_btnRefreshPaths.Click += new System.EventHandler(this.m_btnRefreshPath_Click);
			// 
			// m_rbnRefreshPathAudio
			// 
			this.m_rbnRefreshPathAudio.AutoSize = true;
			this.m_rbnRefreshPathAudio.Location = new System.Drawing.Point(133, 7);
			this.m_rbnRefreshPathAudio.Name = "m_rbnRefreshPathAudio";
			this.m_rbnRefreshPathAudio.Size = new System.Drawing.Size(82, 17);
			this.m_rbnRefreshPathAudio.TabIndex = 1;
			this.m_rbnRefreshPathAudio.Text = "Audio (slow)";
			this.m_rbnRefreshPathAudio.UseVisualStyleBackColor = true;
			// 
			// m_btnRemovePaths
			// 
			this.m_btnRemovePaths.Location = new System.Drawing.Point(268, 19);
			this.m_btnRemovePaths.Name = "m_btnRemovePaths";
			this.m_btnRemovePaths.Size = new System.Drawing.Size(125, 23);
			this.m_btnRemovePaths.TabIndex = 2;
			this.m_btnRemovePaths.Text = "Remove Path(s)";
			this.m_btnRemovePaths.UseVisualStyleBackColor = true;
			this.m_btnRemovePaths.Click += new System.EventHandler(this.m_btnRemovePath_Click);
			// 
			// m_grpRemove
			// 
			this.m_grpRemove.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_grpRemove.Controls.Add(this.m_btnDeleteResults);
			this.m_grpRemove.Controls.Add(this.m_btnDeleteAll);
			this.m_grpRemove.Controls.Add(this.m_btnRemovePaths);
			this.m_grpRemove.Location = new System.Drawing.Point(9, 246);
			this.m_grpRemove.Name = "m_grpRemove";
			this.m_grpRemove.Size = new System.Drawing.Size(399, 48);
			this.m_grpRemove.TabIndex = 3;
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
			this.m_grpRefresh.Controls.Add(this.m_pnlRefreshPaths);
			this.m_grpRefresh.Controls.Add(this.m_pnlRefreshLibrary);
			this.m_grpRefresh.Location = new System.Drawing.Point(9, 161);
			this.m_grpRefresh.Name = "m_grpRefresh";
			this.m_grpRefresh.Size = new System.Drawing.Size(399, 80);
			this.m_grpRefresh.TabIndex = 2;
			this.m_grpRefresh.TabStop = false;
			this.m_grpRefresh.Text = "Refresh Library";
			// 
			// m_pnlRefreshPaths
			// 
			this.m_pnlRefreshPaths.Controls.Add(this.m_rbnRefreshPathFiles);
			this.m_pnlRefreshPaths.Controls.Add(this.m_btnRefreshPaths);
			this.m_pnlRefreshPaths.Controls.Add(this.m_rbnRefreshPathAudio);
			this.m_pnlRefreshPaths.Controls.Add(this.m_rbnRefreshPathTags);
			this.m_pnlRefreshPaths.Location = new System.Drawing.Point(3, 16);
			this.m_pnlRefreshPaths.Name = "m_pnlRefreshPaths";
			this.m_pnlRefreshPaths.Size = new System.Drawing.Size(393, 32);
			this.m_pnlRefreshPaths.TabIndex = 0;
			// 
			// m_pnlRefreshLibrary
			// 
			this.m_pnlRefreshLibrary.Controls.Add(this.m_btnRefresh);
			this.m_pnlRefreshLibrary.Controls.Add(this.m_rbnRefreshFiles);
			this.m_pnlRefreshLibrary.Controls.Add(this.m_rbnRefreshAudio);
			this.m_pnlRefreshLibrary.Controls.Add(this.m_rbnRefreshTags);
			this.m_pnlRefreshLibrary.Location = new System.Drawing.Point(3, 46);
			this.m_pnlRefreshLibrary.Name = "m_pnlRefreshLibrary";
			this.m_pnlRefreshLibrary.Size = new System.Drawing.Size(393, 32);
			this.m_pnlRefreshLibrary.TabIndex = 1;
			// 
			// m_btnRefresh
			// 
			this.m_btnRefresh.Location = new System.Drawing.Point(2, 4);
			this.m_btnRefresh.Name = "m_btnRefresh";
			this.m_btnRefresh.Size = new System.Drawing.Size(125, 23);
			this.m_btnRefresh.TabIndex = 0;
			this.m_btnRefresh.Text = "Refresh Library";
			this.m_btnRefresh.UseVisualStyleBackColor = true;
			this.m_btnRefresh.Click += new System.EventHandler(this.m_btnRefresh_Click);
			// 
			// m_rbnRefreshFiles
			// 
			this.m_rbnRefreshFiles.AutoSize = true;
			this.m_rbnRefreshFiles.Location = new System.Drawing.Point(316, 6);
			this.m_rbnRefreshFiles.Name = "m_rbnRefreshFiles";
			this.m_rbnRefreshFiles.Size = new System.Drawing.Size(72, 17);
			this.m_rbnRefreshFiles.TabIndex = 3;
			this.m_rbnRefreshFiles.Text = "Files (fast)";
			this.m_rbnRefreshFiles.UseVisualStyleBackColor = true;
			// 
			// m_rbnRefreshAudio
			// 
			this.m_rbnRefreshAudio.AutoSize = true;
			this.m_rbnRefreshAudio.Location = new System.Drawing.Point(133, 6);
			this.m_rbnRefreshAudio.Name = "m_rbnRefreshAudio";
			this.m_rbnRefreshAudio.Size = new System.Drawing.Size(82, 17);
			this.m_rbnRefreshAudio.TabIndex = 1;
			this.m_rbnRefreshAudio.Text = "Audio (slow)";
			this.m_rbnRefreshAudio.UseVisualStyleBackColor = true;
			// 
			// m_rbnRefreshTags
			// 
			this.m_rbnRefreshTags.AutoSize = true;
			this.m_rbnRefreshTags.Checked = true;
			this.m_rbnRefreshTags.Location = new System.Drawing.Point(218, 6);
			this.m_rbnRefreshTags.Name = "m_rbnRefreshTags";
			this.m_rbnRefreshTags.Size = new System.Drawing.Size(94, 17);
			this.m_rbnRefreshTags.TabIndex = 2;
			this.m_rbnRefreshTags.TabStop = true;
			this.m_rbnRefreshTags.Text = "Tags (medium)";
			this.m_rbnRefreshTags.UseVisualStyleBackColor = true;
			// 
			// m_gbxLibraryTools
			// 
			this.m_gbxLibraryTools.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_gbxLibraryTools.Controls.Add(this.m_btnOptimize);
			this.m_gbxLibraryTools.Controls.Add(this.m_btnResetPlayCounts);
			this.m_gbxLibraryTools.Location = new System.Drawing.Point(9, 300);
			this.m_gbxLibraryTools.Name = "m_gbxLibraryTools";
			this.m_gbxLibraryTools.Size = new System.Drawing.Size(399, 48);
			this.m_gbxLibraryTools.TabIndex = 4;
			this.m_gbxLibraryTools.TabStop = false;
			this.m_gbxLibraryTools.Text = "Library Tools";
			// 
			// m_btnOptimize
			// 
			this.m_btnOptimize.Location = new System.Drawing.Point(137, 19);
			this.m_btnOptimize.Name = "m_btnOptimize";
			this.m_btnOptimize.Size = new System.Drawing.Size(125, 23);
			this.m_btnOptimize.TabIndex = 1;
			this.m_btnOptimize.Text = "Optimize Library";
			this.m_btnOptimize.UseVisualStyleBackColor = true;
			this.m_btnOptimize.Click += new System.EventHandler(this.m_btnOptimize_Click);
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
			this.m_pbProgress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_pbProgress.Location = new System.Drawing.Point(15, 387);
			this.m_pbProgress.Name = "m_pbProgress";
			this.m_pbProgress.Size = new System.Drawing.Size(393, 23);
			this.m_pbProgress.TabIndex = 6;
			// 
			// m_grpPaths
			// 
			this.m_grpPaths.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
						| System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_grpPaths.Controls.Add(this.m_lbxPaths);
			this.m_grpPaths.Location = new System.Drawing.Point(9, 8);
			this.m_grpPaths.Name = "m_grpPaths";
			this.m_grpPaths.Size = new System.Drawing.Size(399, 96);
			this.m_grpPaths.TabIndex = 0;
			this.m_grpPaths.TabStop = false;
			this.m_grpPaths.Text = "Library Paths";
			// 
			// FrmLibraryMaint
			// 
			this.AllowDrop = true;
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.ClientSize = new System.Drawing.Size(420, 418);
			this.Controls.Add(this.m_grpPaths);
			this.Controls.Add(this.m_pbProgress);
			this.Controls.Add(this.m_gbxLibraryTools);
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
			this.m_pnlRefreshPaths.ResumeLayout(false);
			this.m_pnlRefreshPaths.PerformLayout();
			this.m_pnlRefreshLibrary.ResumeLayout(false);
			this.m_pnlRefreshLibrary.PerformLayout();
			this.m_gbxLibraryTools.ResumeLayout(false);
			this.m_grpPaths.ResumeLayout(false);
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
		private System.Windows.Forms.ListBox m_lbxPaths;
		private System.Windows.Forms.Button m_btnRefreshPaths;
		private System.Windows.Forms.Button m_btnRemovePaths;
		private System.Windows.Forms.GroupBox m_gbxLibraryTools;
		private System.Windows.Forms.Button m_btnResetPlayCounts;
		private System.Windows.Forms.ProgressBar m_pbProgress;
		private System.Windows.Forms.RadioButton m_rbnRefreshTags;
		private System.Windows.Forms.RadioButton m_rbnRefreshAudio;
		private System.Windows.Forms.Button m_btnRefresh;
		private System.Windows.Forms.RadioButton m_rbnRefreshFiles;
		private System.Windows.Forms.RadioButton m_rbnRefreshPathFiles;
		private System.Windows.Forms.RadioButton m_rbnRefreshPathTags;
		private System.Windows.Forms.RadioButton m_rbnRefreshPathAudio;
		private System.Windows.Forms.Button m_btnOptimize;
		private System.Windows.Forms.Panel m_pnlRefreshLibrary;
		private System.Windows.Forms.Panel m_pnlRefreshPaths;
		private System.Windows.Forms.GroupBox m_grpPaths;
	}
}