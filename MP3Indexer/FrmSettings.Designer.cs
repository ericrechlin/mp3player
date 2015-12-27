namespace MP3Player
{
	partial class FrmSettings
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
			this.m_chkAlwaysOnTopCompact = new System.Windows.Forms.CheckBox();
			this.m_btnSave = new System.Windows.Forms.Button();
			this.m_btnCancel = new System.Windows.Forms.Button();
			this.m_chkRefreshLoadingPlaylist = new System.Windows.Forms.CheckBox();
			this.m_chkRefreshPlaylistAdd = new System.Windows.Forms.CheckBox();
			this.m_chkShowInTaskbar = new System.Windows.Forms.CheckBox();
			this.m_chkShowInTray = new System.Windows.Forms.CheckBox();
			this.m_chkRememberPlaylist = new System.Windows.Forms.CheckBox();
			this.m_txtDefaultPlaylistFile = new System.Windows.Forms.TextBox();
			this.m_chkSmoothPlayPause = new System.Windows.Forms.CheckBox();
			this.m_chkTrackPlayCounts = new System.Windows.Forms.CheckBox();
			this.m_chkRetainTimestamp = new System.Windows.Forms.CheckBox();
			this.m_grpDefaultAction = new System.Windows.Forms.GroupBox();
			this.m_rbReplace = new System.Windows.Forms.RadioButton();
			this.m_rbPlay = new System.Windows.Forms.RadioButton();
			this.m_rbEnqueue = new System.Windows.Forms.RadioButton();
			this.m_chkIgnoreTheSort = new System.Windows.Forms.CheckBox();
			this.m_chkSingleInstance = new System.Windows.Forms.CheckBox();
			this.m_gbDefaultFileAction = new System.Windows.Forms.GroupBox();
			this.m_rbReplaceFile = new System.Windows.Forms.RadioButton();
			this.m_rbPlayFile = new System.Windows.Forms.RadioButton();
			this.m_rbEnqueueFile = new System.Windows.Forms.RadioButton();
			this.m_chkShowPlaylistIndexInCompactMode = new System.Windows.Forms.CheckBox();
			this.m_grpDefaultAction.SuspendLayout();
			this.m_gbDefaultFileAction.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_chkAlwaysOnTopCompact
			// 
			this.m_chkAlwaysOnTopCompact.AutoSize = true;
			this.m_chkAlwaysOnTopCompact.Location = new System.Drawing.Point(12, 12);
			this.m_chkAlwaysOnTopCompact.Name = "m_chkAlwaysOnTopCompact";
			this.m_chkAlwaysOnTopCompact.Size = new System.Drawing.Size(184, 17);
			this.m_chkAlwaysOnTopCompact.TabIndex = 0;
			this.m_chkAlwaysOnTopCompact.Text = "Always On Top in Compact Mode";
			this.m_chkAlwaysOnTopCompact.UseVisualStyleBackColor = true;
			// 
			// m_btnSave
			// 
			this.m_btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnSave.Location = new System.Drawing.Point(390, 286);
			this.m_btnSave.Name = "m_btnSave";
			this.m_btnSave.Size = new System.Drawing.Size(75, 23);
			this.m_btnSave.TabIndex = 16;
			this.m_btnSave.Text = "Save";
			this.m_btnSave.UseVisualStyleBackColor = true;
			this.m_btnSave.Click += new System.EventHandler(this.m_btnSave_Click);
			// 
			// m_btnCancel
			// 
			this.m_btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.m_btnCancel.Location = new System.Drawing.Point(471, 286);
			this.m_btnCancel.Name = "m_btnCancel";
			this.m_btnCancel.Size = new System.Drawing.Size(75, 23);
			this.m_btnCancel.TabIndex = 15;
			this.m_btnCancel.Text = "Cancel";
			this.m_btnCancel.UseVisualStyleBackColor = true;
			this.m_btnCancel.Click += new System.EventHandler(this.m_btnCancel_Click);
			// 
			// m_chkRefreshLoadingPlaylist
			// 
			this.m_chkRefreshLoadingPlaylist.AutoSize = true;
			this.m_chkRefreshLoadingPlaylist.Location = new System.Drawing.Point(286, 104);
			this.m_chkRefreshLoadingPlaylist.Name = "m_chkRefreshLoadingPlaylist";
			this.m_chkRefreshLoadingPlaylist.Size = new System.Drawing.Size(169, 17);
			this.m_chkRefreshLoadingPlaylist.TabIndex = 10;
			this.m_chkRefreshLoadingPlaylist.Text = "Refresh Full Playlist After Load";
			this.m_chkRefreshLoadingPlaylist.UseVisualStyleBackColor = true;
			// 
			// m_chkRefreshPlaylistAdd
			// 
			this.m_chkRefreshPlaylistAdd.AutoSize = true;
			this.m_chkRefreshPlaylistAdd.Location = new System.Drawing.Point(286, 127);
			this.m_chkRefreshPlaylistAdd.Name = "m_chkRefreshPlaylistAdd";
			this.m_chkRefreshPlaylistAdd.Size = new System.Drawing.Size(193, 17);
			this.m_chkRefreshPlaylistAdd.TabIndex = 11;
			this.m_chkRefreshPlaylistAdd.Text = "Refresh Metadata After Playlist Add";
			this.m_chkRefreshPlaylistAdd.UseVisualStyleBackColor = true;
			// 
			// m_chkShowInTaskbar
			// 
			this.m_chkShowInTaskbar.AutoSize = true;
			this.m_chkShowInTaskbar.Location = new System.Drawing.Point(12, 58);
			this.m_chkShowInTaskbar.Name = "m_chkShowInTaskbar";
			this.m_chkShowInTaskbar.Size = new System.Drawing.Size(107, 17);
			this.m_chkShowInTaskbar.TabIndex = 2;
			this.m_chkShowInTaskbar.Text = "Show In Taskbar";
			this.m_chkShowInTaskbar.UseVisualStyleBackColor = true;
			// 
			// m_chkShowInTray
			// 
			this.m_chkShowInTray.AutoSize = true;
			this.m_chkShowInTray.Location = new System.Drawing.Point(12, 81);
			this.m_chkShowInTray.Name = "m_chkShowInTray";
			this.m_chkShowInTray.Size = new System.Drawing.Size(126, 17);
			this.m_chkShowInTray.TabIndex = 3;
			this.m_chkShowInTray.Text = "Show In System Tray";
			this.m_chkShowInTray.UseVisualStyleBackColor = true;
			// 
			// m_chkRememberPlaylist
			// 
			this.m_chkRememberPlaylist.AutoSize = true;
			this.m_chkRememberPlaylist.Location = new System.Drawing.Point(12, 104);
			this.m_chkRememberPlaylist.Name = "m_chkRememberPlaylist";
			this.m_chkRememberPlaylist.Size = new System.Drawing.Size(205, 17);
			this.m_chkRememberPlaylist.TabIndex = 4;
			this.m_chkRememberPlaylist.Text = "Remember Playlist Between Sessions:";
			this.m_chkRememberPlaylist.UseVisualStyleBackColor = true;
			// 
			// m_txtDefaultPlaylistFile
			// 
			this.m_txtDefaultPlaylistFile.Location = new System.Drawing.Point(32, 127);
			this.m_txtDefaultPlaylistFile.Name = "m_txtDefaultPlaylistFile";
			this.m_txtDefaultPlaylistFile.Size = new System.Drawing.Size(219, 20);
			this.m_txtDefaultPlaylistFile.TabIndex = 5;
			// 
			// m_chkSmoothPlayPause
			// 
			this.m_chkSmoothPlayPause.AutoSize = true;
			this.m_chkSmoothPlayPause.Location = new System.Drawing.Point(286, 12);
			this.m_chkSmoothPlayPause.Name = "m_chkSmoothPlayPause";
			this.m_chkSmoothPlayPause.Size = new System.Drawing.Size(120, 17);
			this.m_chkSmoothPlayPause.TabIndex = 6;
			this.m_chkSmoothPlayPause.Text = "Smooth Play/Pause";
			this.m_chkSmoothPlayPause.UseVisualStyleBackColor = true;
			// 
			// m_chkTrackPlayCounts
			// 
			this.m_chkTrackPlayCounts.AutoSize = true;
			this.m_chkTrackPlayCounts.Location = new System.Drawing.Point(286, 35);
			this.m_chkTrackPlayCounts.Name = "m_chkTrackPlayCounts";
			this.m_chkTrackPlayCounts.Size = new System.Drawing.Size(113, 17);
			this.m_chkTrackPlayCounts.TabIndex = 7;
			this.m_chkTrackPlayCounts.Text = "Track Play Counts";
			this.m_chkTrackPlayCounts.UseVisualStyleBackColor = true;
			// 
			// m_chkRetainTimestamp
			// 
			this.m_chkRetainTimestamp.AutoSize = true;
			this.m_chkRetainTimestamp.Location = new System.Drawing.Point(286, 58);
			this.m_chkRetainTimestamp.Name = "m_chkRetainTimestamp";
			this.m_chkRetainTimestamp.Size = new System.Drawing.Size(201, 17);
			this.m_chkRetainTimestamp.TabIndex = 8;
			this.m_chkRetainTimestamp.Text = "Retain Timestamp When Saving Tag";
			this.m_chkRetainTimestamp.UseVisualStyleBackColor = true;
			// 
			// m_grpDefaultAction
			// 
			this.m_grpDefaultAction.Controls.Add(this.m_rbReplace);
			this.m_grpDefaultAction.Controls.Add(this.m_rbPlay);
			this.m_grpDefaultAction.Controls.Add(this.m_rbEnqueue);
			this.m_grpDefaultAction.Location = new System.Drawing.Point(12, 185);
			this.m_grpDefaultAction.Name = "m_grpDefaultAction";
			this.m_grpDefaultAction.Size = new System.Drawing.Size(260, 90);
			this.m_grpDefaultAction.TabIndex = 13;
			this.m_grpDefaultAction.TabStop = false;
			this.m_grpDefaultAction.Text = "Default Library Action";
			// 
			// m_rbReplace
			// 
			this.m_rbReplace.AutoSize = true;
			this.m_rbReplace.Location = new System.Drawing.Point(20, 65);
			this.m_rbReplace.Name = "m_rbReplace";
			this.m_rbReplace.Size = new System.Drawing.Size(142, 17);
			this.m_rbReplace.TabIndex = 2;
			this.m_rbReplace.TabStop = true;
			this.m_rbReplace.Text = "Replace playlist and play";
			this.m_rbReplace.UseVisualStyleBackColor = true;
			// 
			// m_rbPlay
			// 
			this.m_rbPlay.AutoSize = true;
			this.m_rbPlay.Location = new System.Drawing.Point(20, 42);
			this.m_rbPlay.Name = "m_rbPlay";
			this.m_rbPlay.Size = new System.Drawing.Size(111, 17);
			this.m_rbPlay.TabIndex = 1;
			this.m_rbPlay.TabStop = true;
			this.m_rbPlay.Text = "Enqueue and play";
			this.m_rbPlay.UseVisualStyleBackColor = true;
			// 
			// m_rbEnqueue
			// 
			this.m_rbEnqueue.AutoSize = true;
			this.m_rbEnqueue.Location = new System.Drawing.Point(20, 19);
			this.m_rbEnqueue.Name = "m_rbEnqueue";
			this.m_rbEnqueue.Size = new System.Drawing.Size(177, 17);
			this.m_rbEnqueue.TabIndex = 0;
			this.m_rbEnqueue.TabStop = true;
			this.m_rbEnqueue.Text = "Enqueue, play only if not playing";
			this.m_rbEnqueue.UseVisualStyleBackColor = true;
			// 
			// m_chkIgnoreTheSort
			// 
			this.m_chkIgnoreTheSort.AutoSize = true;
			this.m_chkIgnoreTheSort.Location = new System.Drawing.Point(286, 81);
			this.m_chkIgnoreTheSort.Name = "m_chkIgnoreTheSort";
			this.m_chkIgnoreTheSort.Size = new System.Drawing.Size(159, 17);
			this.m_chkIgnoreTheSort.TabIndex = 9;
			this.m_chkIgnoreTheSort.Text = "Ignore \"The \" When Sorting";
			this.m_chkIgnoreTheSort.UseVisualStyleBackColor = true;
			// 
			// m_chkSingleInstance
			// 
			this.m_chkSingleInstance.AutoSize = true;
			this.m_chkSingleInstance.Location = new System.Drawing.Point(12, 35);
			this.m_chkSingleInstance.Name = "m_chkSingleInstance";
			this.m_chkSingleInstance.Size = new System.Drawing.Size(183, 17);
			this.m_chkSingleInstance.TabIndex = 1;
			this.m_chkSingleInstance.Text = "Force Single Instance of Program";
			this.m_chkSingleInstance.UseVisualStyleBackColor = true;
			// 
			// m_gbDefaultFileAction
			// 
			this.m_gbDefaultFileAction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_gbDefaultFileAction.Controls.Add(this.m_rbReplaceFile);
			this.m_gbDefaultFileAction.Controls.Add(this.m_rbPlayFile);
			this.m_gbDefaultFileAction.Controls.Add(this.m_rbEnqueueFile);
			this.m_gbDefaultFileAction.Location = new System.Drawing.Point(286, 185);
			this.m_gbDefaultFileAction.Name = "m_gbDefaultFileAction";
			this.m_gbDefaultFileAction.Size = new System.Drawing.Size(260, 90);
			this.m_gbDefaultFileAction.TabIndex = 14;
			this.m_gbDefaultFileAction.TabStop = false;
			this.m_gbDefaultFileAction.Text = "Default File Action";
			// 
			// m_rbReplaceFile
			// 
			this.m_rbReplaceFile.AutoSize = true;
			this.m_rbReplaceFile.Location = new System.Drawing.Point(20, 65);
			this.m_rbReplaceFile.Name = "m_rbReplaceFile";
			this.m_rbReplaceFile.Size = new System.Drawing.Size(142, 17);
			this.m_rbReplaceFile.TabIndex = 2;
			this.m_rbReplaceFile.TabStop = true;
			this.m_rbReplaceFile.Text = "Replace playlist and play";
			this.m_rbReplaceFile.UseVisualStyleBackColor = true;
			// 
			// m_rbPlayFile
			// 
			this.m_rbPlayFile.AutoSize = true;
			this.m_rbPlayFile.Location = new System.Drawing.Point(20, 42);
			this.m_rbPlayFile.Name = "m_rbPlayFile";
			this.m_rbPlayFile.Size = new System.Drawing.Size(111, 17);
			this.m_rbPlayFile.TabIndex = 1;
			this.m_rbPlayFile.TabStop = true;
			this.m_rbPlayFile.Text = "Enqueue and play";
			this.m_rbPlayFile.UseVisualStyleBackColor = true;
			// 
			// m_rbEnqueueFile
			// 
			this.m_rbEnqueueFile.AutoSize = true;
			this.m_rbEnqueueFile.Location = new System.Drawing.Point(20, 19);
			this.m_rbEnqueueFile.Name = "m_rbEnqueueFile";
			this.m_rbEnqueueFile.Size = new System.Drawing.Size(177, 17);
			this.m_rbEnqueueFile.TabIndex = 0;
			this.m_rbEnqueueFile.TabStop = true;
			this.m_rbEnqueueFile.Text = "Enqueue, play only if not playing";
			this.m_rbEnqueueFile.UseVisualStyleBackColor = true;
			// 
			// m_chkShowPlaylistIndexInCompactMode
			// 
			this.m_chkShowPlaylistIndexInCompactMode.AutoSize = true;
			this.m_chkShowPlaylistIndexInCompactMode.Location = new System.Drawing.Point(286, 150);
			this.m_chkShowPlaylistIndexInCompactMode.Name = "m_chkShowPlaylistIndexInCompactMode";
			this.m_chkShowPlaylistIndexInCompactMode.Size = new System.Drawing.Size(204, 17);
			this.m_chkShowPlaylistIndexInCompactMode.TabIndex = 12;
			this.m_chkShowPlaylistIndexInCompactMode.Text = "Show Playlist Index In Compact Mode";
			this.m_chkShowPlaylistIndexInCompactMode.UseVisualStyleBackColor = true;
			// 
			// FrmSettings
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.CancelButton = this.m_btnCancel;
			this.ClientSize = new System.Drawing.Size(558, 321);
			this.Controls.Add(this.m_gbDefaultFileAction);
			this.Controls.Add(this.m_grpDefaultAction);
			this.Controls.Add(this.m_txtDefaultPlaylistFile);
			this.Controls.Add(this.m_btnCancel);
			this.Controls.Add(this.m_btnSave);
			this.Controls.Add(this.m_chkRememberPlaylist);
			this.Controls.Add(this.m_chkIgnoreTheSort);
			this.Controls.Add(this.m_chkRetainTimestamp);
			this.Controls.Add(this.m_chkTrackPlayCounts);
			this.Controls.Add(this.m_chkSmoothPlayPause);
			this.Controls.Add(this.m_chkShowInTray);
			this.Controls.Add(this.m_chkShowInTaskbar);
			this.Controls.Add(this.m_chkShowPlaylistIndexInCompactMode);
			this.Controls.Add(this.m_chkRefreshPlaylistAdd);
			this.Controls.Add(this.m_chkRefreshLoadingPlaylist);
			this.Controls.Add(this.m_chkSingleInstance);
			this.Controls.Add(this.m_chkAlwaysOnTopCompact);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "FrmSettings";
			this.Text = "Settings";
			this.m_grpDefaultAction.ResumeLayout(false);
			this.m_grpDefaultAction.PerformLayout();
			this.m_gbDefaultFileAction.ResumeLayout(false);
			this.m_gbDefaultFileAction.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.CheckBox m_chkAlwaysOnTopCompact;
		private System.Windows.Forms.Button m_btnSave;
		private System.Windows.Forms.Button m_btnCancel;
		private System.Windows.Forms.CheckBox m_chkRefreshLoadingPlaylist;
		private System.Windows.Forms.CheckBox m_chkRefreshPlaylistAdd;
		private System.Windows.Forms.CheckBox m_chkShowInTaskbar;
		private System.Windows.Forms.CheckBox m_chkShowInTray;
		private System.Windows.Forms.CheckBox m_chkRememberPlaylist;
		private System.Windows.Forms.TextBox m_txtDefaultPlaylistFile;
		private System.Windows.Forms.CheckBox m_chkSmoothPlayPause;
		private System.Windows.Forms.CheckBox m_chkTrackPlayCounts;
		private System.Windows.Forms.CheckBox m_chkRetainTimestamp;
		private System.Windows.Forms.GroupBox m_grpDefaultAction;
		private System.Windows.Forms.RadioButton m_rbPlay;
		private System.Windows.Forms.RadioButton m_rbEnqueue;
		private System.Windows.Forms.RadioButton m_rbReplace;
		private System.Windows.Forms.CheckBox m_chkIgnoreTheSort;
		private System.Windows.Forms.CheckBox m_chkSingleInstance;
		private System.Windows.Forms.GroupBox m_gbDefaultFileAction;
		private System.Windows.Forms.RadioButton m_rbReplaceFile;
		private System.Windows.Forms.RadioButton m_rbPlayFile;
		private System.Windows.Forms.RadioButton m_rbEnqueueFile;
		private System.Windows.Forms.CheckBox m_chkShowPlaylistIndexInCompactMode;
	}
}