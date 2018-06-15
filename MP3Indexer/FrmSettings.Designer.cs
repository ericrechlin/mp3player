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
			this.m_grpToastScreen = new System.Windows.Forms.GroupBox();
			this.m_rbAny = new System.Windows.Forms.RadioButton();
			this.m_rbCurrent = new System.Windows.Forms.RadioButton();
			this.m_rbPrimary = new System.Windows.Forms.RadioButton();
			this.m_grpToastPosition = new System.Windows.Forms.GroupBox();
			this.m_rbLowerRight = new System.Windows.Forms.RadioButton();
			this.m_rbUpperRight = new System.Windows.Forms.RadioButton();
			this.m_rbLowerLeft = new System.Windows.Forms.RadioButton();
			this.m_rbUpperLeft = new System.Windows.Forms.RadioButton();
			this.m_chkShowToastNotifications = new System.Windows.Forms.CheckBox();
			this.m_txtToastSize = new System.Windows.Forms.TextBox();
			this.m_lblPixelsWide = new System.Windows.Forms.Label();
			this.m_txtToastDuration = new System.Windows.Forms.TextBox();
			this.m_lblSeconds = new System.Windows.Forms.Label();
			this.m_lblPercent = new System.Windows.Forms.Label();
			this.m_txtTrackPlayCountsPercent = new System.Windows.Forms.TextBox();
			this.m_chkSeekBarInCompact = new System.Windows.Forms.CheckBox();
			this.m_lblPlayPauseKey = new System.Windows.Forms.Label();
			this.m_txtPlayPauseKey = new System.Windows.Forms.TextBox();
			this.m_grpDefaultAction.SuspendLayout();
			this.m_gbDefaultFileAction.SuspendLayout();
			this.m_grpToastScreen.SuspendLayout();
			this.m_grpToastPosition.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_chkAlwaysOnTopCompact
			// 
			this.m_chkAlwaysOnTopCompact.AutoSize = true;
			this.m_chkAlwaysOnTopCompact.Location = new System.Drawing.Point(12, 12);
			this.m_chkAlwaysOnTopCompact.Name = "m_chkAlwaysOnTopCompact";
			this.m_chkAlwaysOnTopCompact.Size = new System.Drawing.Size(176, 17);
			this.m_chkAlwaysOnTopCompact.TabIndex = 0;
			this.m_chkAlwaysOnTopCompact.Text = "Always on top in compact mode";
			this.m_chkAlwaysOnTopCompact.UseVisualStyleBackColor = true;
			// 
			// m_btnSave
			// 
			this.m_btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnSave.Location = new System.Drawing.Point(390, 382);
			this.m_btnSave.Name = "m_btnSave";
			this.m_btnSave.Size = new System.Drawing.Size(75, 23);
			this.m_btnSave.TabIndex = 27;
			this.m_btnSave.Text = "Save";
			this.m_btnSave.UseVisualStyleBackColor = true;
			this.m_btnSave.Click += new System.EventHandler(this.m_btnSave_Click);
			// 
			// m_btnCancel
			// 
			this.m_btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.m_btnCancel.Location = new System.Drawing.Point(471, 382);
			this.m_btnCancel.Name = "m_btnCancel";
			this.m_btnCancel.Size = new System.Drawing.Size(75, 23);
			this.m_btnCancel.TabIndex = 28;
			this.m_btnCancel.Text = "Cancel";
			this.m_btnCancel.UseVisualStyleBackColor = true;
			this.m_btnCancel.Click += new System.EventHandler(this.m_btnCancel_Click);
			// 
			// m_chkRefreshLoadingPlaylist
			// 
			this.m_chkRefreshLoadingPlaylist.AutoSize = true;
			this.m_chkRefreshLoadingPlaylist.Location = new System.Drawing.Point(286, 104);
			this.m_chkRefreshLoadingPlaylist.Name = "m_chkRefreshLoadingPlaylist";
			this.m_chkRefreshLoadingPlaylist.Size = new System.Drawing.Size(160, 17);
			this.m_chkRefreshLoadingPlaylist.TabIndex = 13;
			this.m_chkRefreshLoadingPlaylist.Text = "Refresh full playlist after load";
			this.m_chkRefreshLoadingPlaylist.UseVisualStyleBackColor = true;
			// 
			// m_chkRefreshPlaylistAdd
			// 
			this.m_chkRefreshPlaylistAdd.AutoSize = true;
			this.m_chkRefreshPlaylistAdd.Location = new System.Drawing.Point(286, 127);
			this.m_chkRefreshPlaylistAdd.Name = "m_chkRefreshPlaylistAdd";
			this.m_chkRefreshPlaylistAdd.Size = new System.Drawing.Size(189, 17);
			this.m_chkRefreshPlaylistAdd.TabIndex = 14;
			this.m_chkRefreshPlaylistAdd.Text = "Refresh metadata after playlist add";
			this.m_chkRefreshPlaylistAdd.UseVisualStyleBackColor = true;
			// 
			// m_chkShowInTaskbar
			// 
			this.m_chkShowInTaskbar.AutoSize = true;
			this.m_chkShowInTaskbar.Location = new System.Drawing.Point(12, 81);
			this.m_chkShowInTaskbar.Name = "m_chkShowInTaskbar";
			this.m_chkShowInTaskbar.Size = new System.Drawing.Size(102, 17);
			this.m_chkShowInTaskbar.TabIndex = 3;
			this.m_chkShowInTaskbar.Text = "Show in taskbar";
			this.m_chkShowInTaskbar.UseVisualStyleBackColor = true;
			// 
			// m_chkShowInTray
			// 
			this.m_chkShowInTray.AutoSize = true;
			this.m_chkShowInTray.Location = new System.Drawing.Point(12, 104);
			this.m_chkShowInTray.Name = "m_chkShowInTray";
			this.m_chkShowInTray.Size = new System.Drawing.Size(119, 17);
			this.m_chkShowInTray.TabIndex = 4;
			this.m_chkShowInTray.Text = "Show in system tray";
			this.m_chkShowInTray.UseVisualStyleBackColor = true;
			// 
			// m_chkRememberPlaylist
			// 
			this.m_chkRememberPlaylist.AutoSize = true;
			this.m_chkRememberPlaylist.Location = new System.Drawing.Point(12, 127);
			this.m_chkRememberPlaylist.Name = "m_chkRememberPlaylist";
			this.m_chkRememberPlaylist.Size = new System.Drawing.Size(201, 17);
			this.m_chkRememberPlaylist.TabIndex = 5;
			this.m_chkRememberPlaylist.Text = "Remember playlist between sessions:";
			this.m_chkRememberPlaylist.UseVisualStyleBackColor = true;
			// 
			// m_txtDefaultPlaylistFile
			// 
			this.m_txtDefaultPlaylistFile.Location = new System.Drawing.Point(32, 147);
			this.m_txtDefaultPlaylistFile.Name = "m_txtDefaultPlaylistFile";
			this.m_txtDefaultPlaylistFile.Size = new System.Drawing.Size(219, 20);
			this.m_txtDefaultPlaylistFile.TabIndex = 6;
			// 
			// m_chkSmoothPlayPause
			// 
			this.m_chkSmoothPlayPause.AutoSize = true;
			this.m_chkSmoothPlayPause.Location = new System.Drawing.Point(286, 12);
			this.m_chkSmoothPlayPause.Name = "m_chkSmoothPlayPause";
			this.m_chkSmoothPlayPause.Size = new System.Drawing.Size(118, 17);
			this.m_chkSmoothPlayPause.TabIndex = 7;
			this.m_chkSmoothPlayPause.Text = "Smooth play/pause";
			this.m_chkSmoothPlayPause.UseVisualStyleBackColor = true;
			// 
			// m_chkTrackPlayCounts
			// 
			this.m_chkTrackPlayCounts.AutoSize = true;
			this.m_chkTrackPlayCounts.Location = new System.Drawing.Point(286, 35);
			this.m_chkTrackPlayCounts.Name = "m_chkTrackPlayCounts";
			this.m_chkTrackPlayCounts.Size = new System.Drawing.Size(171, 17);
			this.m_chkTrackPlayCounts.TabIndex = 8;
			this.m_chkTrackPlayCounts.Text = "Track play counts after playing";
			this.m_chkTrackPlayCounts.UseVisualStyleBackColor = true;
			// 
			// m_chkRetainTimestamp
			// 
			this.m_chkRetainTimestamp.AutoSize = true;
			this.m_chkRetainTimestamp.Location = new System.Drawing.Point(286, 58);
			this.m_chkRetainTimestamp.Name = "m_chkRetainTimestamp";
			this.m_chkRetainTimestamp.Size = new System.Drawing.Size(193, 17);
			this.m_chkRetainTimestamp.TabIndex = 11;
			this.m_chkRetainTimestamp.Text = "Retain timestamp when saving tags";
			this.m_chkRetainTimestamp.UseVisualStyleBackColor = true;
			// 
			// m_grpDefaultAction
			// 
			this.m_grpDefaultAction.Controls.Add(this.m_rbReplace);
			this.m_grpDefaultAction.Controls.Add(this.m_rbPlay);
			this.m_grpDefaultAction.Controls.Add(this.m_rbEnqueue);
			this.m_grpDefaultAction.Location = new System.Drawing.Point(12, 280);
			this.m_grpDefaultAction.Name = "m_grpDefaultAction";
			this.m_grpDefaultAction.Size = new System.Drawing.Size(260, 90);
			this.m_grpDefaultAction.TabIndex = 23;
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
			this.m_chkIgnoreTheSort.Size = new System.Drawing.Size(154, 17);
			this.m_chkIgnoreTheSort.TabIndex = 12;
			this.m_chkIgnoreTheSort.Text = "Ignore \"The \" when sorting";
			this.m_chkIgnoreTheSort.UseVisualStyleBackColor = true;
			// 
			// m_chkSingleInstance
			// 
			this.m_chkSingleInstance.AutoSize = true;
			this.m_chkSingleInstance.Location = new System.Drawing.Point(12, 58);
			this.m_chkSingleInstance.Name = "m_chkSingleInstance";
			this.m_chkSingleInstance.Size = new System.Drawing.Size(179, 17);
			this.m_chkSingleInstance.TabIndex = 2;
			this.m_chkSingleInstance.Text = "Force single instance of program";
			this.m_chkSingleInstance.UseVisualStyleBackColor = true;
			// 
			// m_gbDefaultFileAction
			// 
			this.m_gbDefaultFileAction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_gbDefaultFileAction.Controls.Add(this.m_rbReplaceFile);
			this.m_gbDefaultFileAction.Controls.Add(this.m_rbPlayFile);
			this.m_gbDefaultFileAction.Controls.Add(this.m_rbEnqueueFile);
			this.m_gbDefaultFileAction.Location = new System.Drawing.Point(286, 280);
			this.m_gbDefaultFileAction.Name = "m_gbDefaultFileAction";
			this.m_gbDefaultFileAction.Size = new System.Drawing.Size(260, 90);
			this.m_gbDefaultFileAction.TabIndex = 24;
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
			this.m_chkShowPlaylistIndexInCompactMode.Size = new System.Drawing.Size(199, 17);
			this.m_chkShowPlaylistIndexInCompactMode.TabIndex = 15;
			this.m_chkShowPlaylistIndexInCompactMode.Text = "Show playlist index in compact mode";
			this.m_chkShowPlaylistIndexInCompactMode.UseVisualStyleBackColor = true;
			// 
			// m_grpToastScreen
			// 
			this.m_grpToastScreen.Controls.Add(this.m_rbAny);
			this.m_grpToastScreen.Controls.Add(this.m_rbCurrent);
			this.m_grpToastScreen.Controls.Add(this.m_rbPrimary);
			this.m_grpToastScreen.Location = new System.Drawing.Point(12, 203);
			this.m_grpToastScreen.Name = "m_grpToastScreen";
			this.m_grpToastScreen.Size = new System.Drawing.Size(260, 71);
			this.m_grpToastScreen.TabIndex = 21;
			this.m_grpToastScreen.TabStop = false;
			this.m_grpToastScreen.Text = "Toast Notification Screen";
			// 
			// m_rbAny
			// 
			this.m_rbAny.AutoSize = true;
			this.m_rbAny.Location = new System.Drawing.Point(20, 42);
			this.m_rbAny.Name = "m_rbAny";
			this.m_rbAny.Size = new System.Drawing.Size(88, 17);
			this.m_rbAny.TabIndex = 2;
			this.m_rbAny.TabStop = true;
			this.m_rbAny.Text = "From Position";
			this.m_rbAny.UseVisualStyleBackColor = true;
			// 
			// m_rbCurrent
			// 
			this.m_rbCurrent.AutoSize = true;
			this.m_rbCurrent.Location = new System.Drawing.Point(138, 19);
			this.m_rbCurrent.Name = "m_rbCurrent";
			this.m_rbCurrent.Size = new System.Drawing.Size(59, 17);
			this.m_rbCurrent.TabIndex = 1;
			this.m_rbCurrent.TabStop = true;
			this.m_rbCurrent.Text = "Current";
			this.m_rbCurrent.UseVisualStyleBackColor = true;
			// 
			// m_rbPrimary
			// 
			this.m_rbPrimary.AutoSize = true;
			this.m_rbPrimary.Location = new System.Drawing.Point(20, 19);
			this.m_rbPrimary.Name = "m_rbPrimary";
			this.m_rbPrimary.Size = new System.Drawing.Size(59, 17);
			this.m_rbPrimary.TabIndex = 0;
			this.m_rbPrimary.TabStop = true;
			this.m_rbPrimary.Text = "Primary";
			this.m_rbPrimary.UseVisualStyleBackColor = true;
			// 
			// m_grpToastPosition
			// 
			this.m_grpToastPosition.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_grpToastPosition.Controls.Add(this.m_rbLowerRight);
			this.m_grpToastPosition.Controls.Add(this.m_rbUpperRight);
			this.m_grpToastPosition.Controls.Add(this.m_rbLowerLeft);
			this.m_grpToastPosition.Controls.Add(this.m_rbUpperLeft);
			this.m_grpToastPosition.Location = new System.Drawing.Point(286, 203);
			this.m_grpToastPosition.Name = "m_grpToastPosition";
			this.m_grpToastPosition.Size = new System.Drawing.Size(260, 71);
			this.m_grpToastPosition.TabIndex = 22;
			this.m_grpToastPosition.TabStop = false;
			this.m_grpToastPosition.Text = "Toast Notification Position";
			// 
			// m_rbLowerRight
			// 
			this.m_rbLowerRight.AutoSize = true;
			this.m_rbLowerRight.Location = new System.Drawing.Point(122, 42);
			this.m_rbLowerRight.Name = "m_rbLowerRight";
			this.m_rbLowerRight.Size = new System.Drawing.Size(82, 17);
			this.m_rbLowerRight.TabIndex = 3;
			this.m_rbLowerRight.TabStop = true;
			this.m_rbLowerRight.Text = "Lower Right";
			this.m_rbLowerRight.UseVisualStyleBackColor = true;
			// 
			// m_rbUpperRight
			// 
			this.m_rbUpperRight.AutoSize = true;
			this.m_rbUpperRight.Location = new System.Drawing.Point(122, 19);
			this.m_rbUpperRight.Name = "m_rbUpperRight";
			this.m_rbUpperRight.Size = new System.Drawing.Size(82, 17);
			this.m_rbUpperRight.TabIndex = 1;
			this.m_rbUpperRight.TabStop = true;
			this.m_rbUpperRight.Text = "Upper Right";
			this.m_rbUpperRight.UseVisualStyleBackColor = true;
			// 
			// m_rbLowerLeft
			// 
			this.m_rbLowerLeft.AutoSize = true;
			this.m_rbLowerLeft.Location = new System.Drawing.Point(20, 42);
			this.m_rbLowerLeft.Name = "m_rbLowerLeft";
			this.m_rbLowerLeft.Size = new System.Drawing.Size(75, 17);
			this.m_rbLowerLeft.TabIndex = 2;
			this.m_rbLowerLeft.TabStop = true;
			this.m_rbLowerLeft.Text = "Lower Left";
			this.m_rbLowerLeft.UseVisualStyleBackColor = true;
			// 
			// m_rbUpperLeft
			// 
			this.m_rbUpperLeft.AutoSize = true;
			this.m_rbUpperLeft.Location = new System.Drawing.Point(20, 19);
			this.m_rbUpperLeft.Name = "m_rbUpperLeft";
			this.m_rbUpperLeft.Size = new System.Drawing.Size(75, 17);
			this.m_rbUpperLeft.TabIndex = 0;
			this.m_rbUpperLeft.TabStop = true;
			this.m_rbUpperLeft.Text = "Upper Left";
			this.m_rbUpperLeft.UseVisualStyleBackColor = true;
			// 
			// m_chkShowToastNotifications
			// 
			this.m_chkShowToastNotifications.AutoSize = true;
			this.m_chkShowToastNotifications.Location = new System.Drawing.Point(12, 173);
			this.m_chkShowToastNotifications.Name = "m_chkShowToastNotifications";
			this.m_chkShowToastNotifications.Size = new System.Drawing.Size(138, 17);
			this.m_chkShowToastNotifications.TabIndex = 16;
			this.m_chkShowToastNotifications.Text = "Show toast notifications";
			this.m_chkShowToastNotifications.UseVisualStyleBackColor = true;
			// 
			// m_txtToastSize
			// 
			this.m_txtToastSize.Location = new System.Drawing.Point(162, 171);
			this.m_txtToastSize.Name = "m_txtToastSize";
			this.m_txtToastSize.Size = new System.Drawing.Size(55, 20);
			this.m_txtToastSize.TabIndex = 17;
			// 
			// m_lblPixelsWide
			// 
			this.m_lblPixelsWide.AutoSize = true;
			this.m_lblPixelsWide.Location = new System.Drawing.Point(223, 174);
			this.m_lblPixelsWide.Name = "m_lblPixelsWide";
			this.m_lblPixelsWide.Size = new System.Drawing.Size(73, 13);
			this.m_lblPixelsWide.TabIndex = 18;
			this.m_lblPixelsWide.Text = "pixels wide for";
			// 
			// m_txtToastDuration
			// 
			this.m_txtToastDuration.Location = new System.Drawing.Point(309, 171);
			this.m_txtToastDuration.Name = "m_txtToastDuration";
			this.m_txtToastDuration.Size = new System.Drawing.Size(55, 20);
			this.m_txtToastDuration.TabIndex = 19;
			// 
			// m_lblSeconds
			// 
			this.m_lblSeconds.AutoSize = true;
			this.m_lblSeconds.Location = new System.Drawing.Point(370, 174);
			this.m_lblSeconds.Name = "m_lblSeconds";
			this.m_lblSeconds.Size = new System.Drawing.Size(47, 13);
			this.m_lblSeconds.TabIndex = 20;
			this.m_lblSeconds.Text = "seconds";
			// 
			// m_lblPercent
			// 
			this.m_lblPercent.AutoSize = true;
			this.m_lblPercent.Location = new System.Drawing.Point(503, 35);
			this.m_lblPercent.Name = "m_lblPercent";
			this.m_lblPercent.Size = new System.Drawing.Size(43, 13);
			this.m_lblPercent.TabIndex = 10;
			this.m_lblPercent.Text = "percent";
			// 
			// m_txtTrackPlayCountsPercent
			// 
			this.m_txtTrackPlayCountsPercent.Location = new System.Drawing.Point(457, 33);
			this.m_txtTrackPlayCountsPercent.Name = "m_txtTrackPlayCountsPercent";
			this.m_txtTrackPlayCountsPercent.Size = new System.Drawing.Size(39, 20);
			this.m_txtTrackPlayCountsPercent.TabIndex = 9;
			// 
			// m_chkSeekBarInCompact
			// 
			this.m_chkSeekBarInCompact.AutoSize = true;
			this.m_chkSeekBarInCompact.Location = new System.Drawing.Point(12, 35);
			this.m_chkSeekBarInCompact.Name = "m_chkSeekBarInCompact";
			this.m_chkSeekBarInCompact.Size = new System.Drawing.Size(181, 17);
			this.m_chkSeekBarInCompact.TabIndex = 1;
			this.m_chkSeekBarInCompact.Text = "Show seek bar in compact mode";
			this.m_chkSeekBarInCompact.UseVisualStyleBackColor = true;
			// 
			// m_lblPlayPauseKey
			// 
			this.m_lblPlayPauseKey.AutoSize = true;
			this.m_lblPlayPauseKey.Location = new System.Drawing.Point(12, 385);
			this.m_lblPlayPauseKey.Name = "m_lblPlayPauseKey";
			this.m_lblPlayPauseKey.Size = new System.Drawing.Size(135, 13);
			this.m_lblPlayPauseKey.TabIndex = 25;
			this.m_lblPlayPauseKey.Text = "Play/Pause Global Hotkey:";
			// 
			// m_txtPlayPauseKey
			// 
			this.m_txtPlayPauseKey.Location = new System.Drawing.Point(151, 382);
			this.m_txtPlayPauseKey.Name = "m_txtPlayPauseKey";
			this.m_txtPlayPauseKey.Size = new System.Drawing.Size(100, 20);
			this.m_txtPlayPauseKey.TabIndex = 26;
			// 
			// FrmSettings
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.CancelButton = this.m_btnCancel;
			this.ClientSize = new System.Drawing.Size(558, 417);
			this.Controls.Add(this.m_txtPlayPauseKey);
			this.Controls.Add(this.m_lblPlayPauseKey);
			this.Controls.Add(this.m_chkSeekBarInCompact);
			this.Controls.Add(this.m_txtTrackPlayCountsPercent);
			this.Controls.Add(this.m_lblPercent);
			this.Controls.Add(this.m_lblSeconds);
			this.Controls.Add(this.m_lblPixelsWide);
			this.Controls.Add(this.m_txtToastDuration);
			this.Controls.Add(this.m_txtToastSize);
			this.Controls.Add(this.m_grpToastPosition);
			this.Controls.Add(this.m_gbDefaultFileAction);
			this.Controls.Add(this.m_grpToastScreen);
			this.Controls.Add(this.m_grpDefaultAction);
			this.Controls.Add(this.m_txtDefaultPlaylistFile);
			this.Controls.Add(this.m_btnCancel);
			this.Controls.Add(this.m_btnSave);
			this.Controls.Add(this.m_chkShowToastNotifications);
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
			this.Load += new System.EventHandler(this.FrmSettings_Load);
			this.m_grpDefaultAction.ResumeLayout(false);
			this.m_grpDefaultAction.PerformLayout();
			this.m_gbDefaultFileAction.ResumeLayout(false);
			this.m_gbDefaultFileAction.PerformLayout();
			this.m_grpToastScreen.ResumeLayout(false);
			this.m_grpToastScreen.PerformLayout();
			this.m_grpToastPosition.ResumeLayout(false);
			this.m_grpToastPosition.PerformLayout();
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
		private System.Windows.Forms.GroupBox m_grpToastScreen;
		private System.Windows.Forms.RadioButton m_rbAny;
		private System.Windows.Forms.RadioButton m_rbCurrent;
		private System.Windows.Forms.RadioButton m_rbPrimary;
		private System.Windows.Forms.GroupBox m_grpToastPosition;
		private System.Windows.Forms.RadioButton m_rbUpperRight;
		private System.Windows.Forms.RadioButton m_rbLowerLeft;
		private System.Windows.Forms.RadioButton m_rbUpperLeft;
		private System.Windows.Forms.RadioButton m_rbLowerRight;
		private System.Windows.Forms.CheckBox m_chkShowToastNotifications;
		private System.Windows.Forms.TextBox m_txtToastSize;
		private System.Windows.Forms.Label m_lblPixelsWide;
		private System.Windows.Forms.TextBox m_txtToastDuration;
		private System.Windows.Forms.Label m_lblSeconds;
		private System.Windows.Forms.Label m_lblPercent;
		private System.Windows.Forms.TextBox m_txtTrackPlayCountsPercent;
		private System.Windows.Forms.CheckBox m_chkSeekBarInCompact;
		private System.Windows.Forms.Label m_lblPlayPauseKey;
		private System.Windows.Forms.TextBox m_txtPlayPauseKey;
	}
}