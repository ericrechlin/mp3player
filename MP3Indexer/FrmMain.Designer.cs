namespace MP3Player
{
	partial class FrmMain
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
			this.m_btnMenu = new System.Windows.Forms.Button();
			this.m_lvLibrary = new System.Windows.Forms.ListView();
			this.m_chArtist = new System.Windows.Forms.ColumnHeader();
			this.m_chAlbum = new System.Windows.Forms.ColumnHeader();
			this.m_chTitle = new System.Windows.Forms.ColumnHeader();
			this.m_chTrack = new System.Windows.Forms.ColumnHeader();
			this.m_chYear = new System.Windows.Forms.ColumnHeader();
			this.m_chBitrate = new System.Windows.Forms.ColumnHeader();
			this.m_chDuration = new System.Windows.Forms.ColumnHeader();
			this.m_chFilename = new System.Windows.Forms.ColumnHeader();
			this.m_btnSearch = new System.Windows.Forms.Button();
			this.m_txtSearch = new System.Windows.Forms.TextBox();
			this.m_chkArtist = new System.Windows.Forms.CheckBox();
			this.m_chkAlbum = new System.Windows.Forms.CheckBox();
			this.m_chkTitle = new System.Windows.Forms.CheckBox();
			this.m_pnlTracks = new System.Windows.Forms.Panel();
			this.m_splTracks = new System.Windows.Forms.Splitter();
			this.m_pnlPlaylist = new System.Windows.Forms.Panel();
			this.m_lvPlaylist = new System.Windows.Forms.ListView();
			this.m_chNumber = new System.Windows.Forms.ColumnHeader();
			this.m_chArtistPlaylist = new System.Windows.Forms.ColumnHeader();
			this.m_chAlbumPlaylist = new System.Windows.Forms.ColumnHeader();
			this.m_chTitlePlaylist = new System.Windows.Forms.ColumnHeader();
			this.m_chTrackPlaylist = new System.Windows.Forms.ColumnHeader();
			this.m_chYearPlaylist = new System.Windows.Forms.ColumnHeader();
			this.m_chBitratePlaylist = new System.Windows.Forms.ColumnHeader();
			this.m_chTimePlaylist = new System.Windows.Forms.ColumnHeader();
			this.m_chFilenamePlaylist = new System.Windows.Forms.ColumnHeader();
			this.m_splPlaylist = new System.Windows.Forms.Splitter();
			this.m_pbAlbumArt = new System.Windows.Forms.PictureBox();
			this.m_lblResultsInfo = new System.Windows.Forms.Label();
			this.m_pnlMain = new System.Windows.Forms.Panel();
			this.m_pnlLower = new System.Windows.Forms.Panel();
			this.m_pnlUpper = new System.Windows.Forms.Panel();
			this.m_pnlPlayers = new System.Windows.Forms.Panel();
			this.m_pnlPlayer1 = new MP3Player.PnlPlayer();
			this.m_lblPlaylistDetails = new System.Windows.Forms.Label();
			this.m_btnMetadata = new System.Windows.Forms.Button();
			this.m_btnCompact = new System.Windows.Forms.Button();
			this.m_chkGenre = new System.Windows.Forms.CheckBox();
			this.m_chkYear = new System.Windows.Forms.CheckBox();
			this.m_pnlTracks.SuspendLayout();
			this.m_pnlPlaylist.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.m_pbAlbumArt)).BeginInit();
			this.m_pnlMain.SuspendLayout();
			this.m_pnlLower.SuspendLayout();
			this.m_pnlUpper.SuspendLayout();
			this.m_pnlPlayers.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_btnMenu
			// 
			this.m_btnMenu.Location = new System.Drawing.Point(12, 12);
			this.m_btnMenu.Name = "m_btnMenu";
			this.m_btnMenu.Size = new System.Drawing.Size(60, 23);
			this.m_btnMenu.TabIndex = 0;
			this.m_btnMenu.Text = "Menu";
			this.m_btnMenu.UseVisualStyleBackColor = true;
			this.m_btnMenu.Click += new System.EventHandler(this.m_btnMenu_Click);
			// 
			// m_lvLibrary
			// 
			this.m_lvLibrary.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.m_chArtist,
            this.m_chAlbum,
            this.m_chTitle,
            this.m_chTrack,
            this.m_chYear,
            this.m_chBitrate,
            this.m_chDuration,
            this.m_chFilename});
			this.m_lvLibrary.Dock = System.Windows.Forms.DockStyle.Fill;
			this.m_lvLibrary.FullRowSelect = true;
			this.m_lvLibrary.HideSelection = false;
			this.m_lvLibrary.Location = new System.Drawing.Point(0, 0);
			this.m_lvLibrary.Name = "m_lvLibrary";
			this.m_lvLibrary.Size = new System.Drawing.Size(1230, 302);
			this.m_lvLibrary.TabIndex = 0;
			this.m_lvLibrary.UseCompatibleStateImageBehavior = false;
			this.m_lvLibrary.View = System.Windows.Forms.View.Details;
			this.m_lvLibrary.MouseClick += new System.Windows.Forms.MouseEventHandler(this.m_lvLibrary_MouseClick);
			this.m_lvLibrary.DoubleClick += new System.EventHandler(this.m_lvLibrary_DoubleClick);
			this.m_lvLibrary.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.m_lvLibrary_ColumnClick);
			this.m_lvLibrary.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.m_lvLibrary_KeyPress);
			this.m_lvLibrary.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.m_lvLibrary_ItemDrag);
			// 
			// m_chArtist
			// 
			this.m_chArtist.Text = "Artist";
			this.m_chArtist.Width = 200;
			// 
			// m_chAlbum
			// 
			this.m_chAlbum.Text = "Album";
			this.m_chAlbum.Width = 200;
			// 
			// m_chTitle
			// 
			this.m_chTitle.Text = "Title";
			this.m_chTitle.Width = 200;
			// 
			// m_chTrack
			// 
			this.m_chTrack.Text = "Track";
			this.m_chTrack.Width = 50;
			// 
			// m_chYear
			// 
			this.m_chYear.Text = "Year";
			this.m_chYear.Width = 44;
			// 
			// m_chBitrate
			// 
			this.m_chBitrate.Text = "Bitrate";
			this.m_chBitrate.Width = 45;
			// 
			// m_chDuration
			// 
			this.m_chDuration.Text = "Time";
			this.m_chDuration.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.m_chDuration.Width = 45;
			// 
			// m_chFilename
			// 
			this.m_chFilename.Text = "Filename";
			this.m_chFilename.Width = 500;
			// 
			// m_btnSearch
			// 
			this.m_btnSearch.Location = new System.Drawing.Point(214, 55);
			this.m_btnSearch.Name = "m_btnSearch";
			this.m_btnSearch.Size = new System.Drawing.Size(75, 23);
			this.m_btnSearch.TabIndex = 4;
			this.m_btnSearch.Text = "Search";
			this.m_btnSearch.UseVisualStyleBackColor = true;
			this.m_btnSearch.Click += new System.EventHandler(this.m_btnSearch_Click);
			// 
			// m_txtSearch
			// 
			this.m_txtSearch.Location = new System.Drawing.Point(12, 57);
			this.m_txtSearch.Name = "m_txtSearch";
			this.m_txtSearch.Size = new System.Drawing.Size(196, 20);
			this.m_txtSearch.TabIndex = 3;
			this.m_txtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.m_txtSearch_KeyPress);
			// 
			// m_chkArtist
			// 
			this.m_chkArtist.AutoSize = true;
			this.m_chkArtist.Checked = true;
			this.m_chkArtist.CheckState = System.Windows.Forms.CheckState.Checked;
			this.m_chkArtist.Location = new System.Drawing.Point(12, 89);
			this.m_chkArtist.Name = "m_chkArtist";
			this.m_chkArtist.Size = new System.Drawing.Size(49, 17);
			this.m_chkArtist.TabIndex = 5;
			this.m_chkArtist.Text = "Artist";
			this.m_chkArtist.UseVisualStyleBackColor = true;
			this.m_chkArtist.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.m_txtSearch_KeyPress);
			// 
			// m_chkAlbum
			// 
			this.m_chkAlbum.AutoSize = true;
			this.m_chkAlbum.Location = new System.Drawing.Point(67, 89);
			this.m_chkAlbum.Name = "m_chkAlbum";
			this.m_chkAlbum.Size = new System.Drawing.Size(55, 17);
			this.m_chkAlbum.TabIndex = 6;
			this.m_chkAlbum.Text = "Album";
			this.m_chkAlbum.UseVisualStyleBackColor = true;
			this.m_chkAlbum.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.m_txtSearch_KeyPress);
			// 
			// m_chkTitle
			// 
			this.m_chkTitle.AutoSize = true;
			this.m_chkTitle.Location = new System.Drawing.Point(128, 89);
			this.m_chkTitle.Name = "m_chkTitle";
			this.m_chkTitle.Size = new System.Drawing.Size(46, 17);
			this.m_chkTitle.TabIndex = 7;
			this.m_chkTitle.Text = "Title";
			this.m_chkTitle.UseVisualStyleBackColor = true;
			this.m_chkTitle.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.m_txtSearch_KeyPress);
			// 
			// m_pnlTracks
			// 
			this.m_pnlTracks.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
						| System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_pnlTracks.Controls.Add(this.m_lvLibrary);
			this.m_pnlTracks.Controls.Add(this.m_splTracks);
			this.m_pnlTracks.Controls.Add(this.m_pnlPlaylist);
			this.m_pnlTracks.Location = new System.Drawing.Point(12, 0);
			this.m_pnlTracks.Name = "m_pnlTracks";
			this.m_pnlTracks.Size = new System.Drawing.Size(1230, 510);
			this.m_pnlTracks.TabIndex = 5;
			// 
			// m_splTracks
			// 
			this.m_splTracks.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.m_splTracks.Location = new System.Drawing.Point(0, 302);
			this.m_splTracks.Name = "m_splTracks";
			this.m_splTracks.Size = new System.Drawing.Size(1230, 8);
			this.m_splTracks.TabIndex = 2;
			this.m_splTracks.TabStop = false;
			// 
			// m_pnlPlaylist
			// 
			this.m_pnlPlaylist.Controls.Add(this.m_lvPlaylist);
			this.m_pnlPlaylist.Controls.Add(this.m_splPlaylist);
			this.m_pnlPlaylist.Controls.Add(this.m_pbAlbumArt);
			this.m_pnlPlaylist.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.m_pnlPlaylist.Location = new System.Drawing.Point(0, 310);
			this.m_pnlPlaylist.Name = "m_pnlPlaylist";
			this.m_pnlPlaylist.Size = new System.Drawing.Size(1230, 200);
			this.m_pnlPlaylist.TabIndex = 0;
			// 
			// m_lvPlaylist
			// 
			this.m_lvPlaylist.AllowDrop = true;
			this.m_lvPlaylist.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.m_chNumber,
            this.m_chArtistPlaylist,
            this.m_chAlbumPlaylist,
            this.m_chTitlePlaylist,
            this.m_chTrackPlaylist,
            this.m_chYearPlaylist,
            this.m_chBitratePlaylist,
            this.m_chTimePlaylist,
            this.m_chFilenamePlaylist});
			this.m_lvPlaylist.Dock = System.Windows.Forms.DockStyle.Fill;
			this.m_lvPlaylist.FullRowSelect = true;
			this.m_lvPlaylist.HideSelection = false;
			this.m_lvPlaylist.Location = new System.Drawing.Point(0, 0);
			this.m_lvPlaylist.Name = "m_lvPlaylist";
			this.m_lvPlaylist.Size = new System.Drawing.Size(1026, 200);
			this.m_lvPlaylist.TabIndex = 0;
			this.m_lvPlaylist.UseCompatibleStateImageBehavior = false;
			this.m_lvPlaylist.View = System.Windows.Forms.View.Details;
			this.m_lvPlaylist.MouseClick += new System.Windows.Forms.MouseEventHandler(this.m_lvPlaylist_MouseClick);
			this.m_lvPlaylist.DoubleClick += new System.EventHandler(this.m_lvPlaylist_DoubleClick);
			this.m_lvPlaylist.DragDrop += new System.Windows.Forms.DragEventHandler(this.m_lvPlaylist_DragDrop);
			this.m_lvPlaylist.DragEnter += new System.Windows.Forms.DragEventHandler(this.m_lvPlaylist_DragEnter);
			this.m_lvPlaylist.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.m_lvPlaylist_KeyPress);
			this.m_lvPlaylist.KeyUp += new System.Windows.Forms.KeyEventHandler(this.m_lvPlaylist_KeyUp);
			this.m_lvPlaylist.KeyDown += new System.Windows.Forms.KeyEventHandler(this.m_lvPlaylist_KeyDown);
			this.m_lvPlaylist.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.m_lvPlaylist_ItemDrag);
			// 
			// m_chNumber
			// 
			this.m_chNumber.Text = "#";
			this.m_chNumber.Width = 40;
			// 
			// m_chArtistPlaylist
			// 
			this.m_chArtistPlaylist.Text = "Artist";
			this.m_chArtistPlaylist.Width = 200;
			// 
			// m_chAlbumPlaylist
			// 
			this.m_chAlbumPlaylist.Text = "Album";
			this.m_chAlbumPlaylist.Width = 200;
			// 
			// m_chTitlePlaylist
			// 
			this.m_chTitlePlaylist.Text = "Title";
			this.m_chTitlePlaylist.Width = 200;
			// 
			// m_chTrackPlaylist
			// 
			this.m_chTrackPlaylist.Text = "Track";
			this.m_chTrackPlaylist.Width = 50;
			// 
			// m_chYearPlaylist
			// 
			this.m_chYearPlaylist.Text = "Year";
			this.m_chYearPlaylist.Width = 44;
			// 
			// m_chBitratePlaylist
			// 
			this.m_chBitratePlaylist.Text = "Bitrate";
			this.m_chBitratePlaylist.Width = 45;
			// 
			// m_chTimePlaylist
			// 
			this.m_chTimePlaylist.Text = "Time";
			this.m_chTimePlaylist.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.m_chTimePlaylist.Width = 45;
			// 
			// m_chFilenamePlaylist
			// 
			this.m_chFilenamePlaylist.Text = "Filename";
			this.m_chFilenamePlaylist.Width = 500;
			// 
			// m_splPlaylist
			// 
			this.m_splPlaylist.Dock = System.Windows.Forms.DockStyle.Right;
			this.m_splPlaylist.Location = new System.Drawing.Point(1026, 0);
			this.m_splPlaylist.Name = "m_splPlaylist";
			this.m_splPlaylist.Size = new System.Drawing.Size(4, 200);
			this.m_splPlaylist.TabIndex = 8;
			this.m_splPlaylist.TabStop = false;
			// 
			// m_pbAlbumArt
			// 
			this.m_pbAlbumArt.Dock = System.Windows.Forms.DockStyle.Right;
			this.m_pbAlbumArt.Location = new System.Drawing.Point(1030, 0);
			this.m_pbAlbumArt.Name = "m_pbAlbumArt";
			this.m_pbAlbumArt.Size = new System.Drawing.Size(200, 200);
			this.m_pbAlbumArt.TabIndex = 7;
			this.m_pbAlbumArt.TabStop = false;
			this.m_pbAlbumArt.Click += new System.EventHandler(this.m_pbAlbumArt_Click);
			this.m_pbAlbumArt.SizeChanged += new System.EventHandler(this.m_pbAlbumArt_SizeChanged);
			// 
			// m_lblResultsInfo
			// 
			this.m_lblResultsInfo.AutoSize = true;
			this.m_lblResultsInfo.Location = new System.Drawing.Point(9, 119);
			this.m_lblResultsInfo.Name = "m_lblResultsInfo";
			this.m_lblResultsInfo.Size = new System.Drawing.Size(0, 13);
			this.m_lblResultsInfo.TabIndex = 10;
			this.m_lblResultsInfo.Click += new System.EventHandler(this.m_lblResultsInfo_Click);
			// 
			// m_pnlMain
			// 
			this.m_pnlMain.Controls.Add(this.m_pnlLower);
			this.m_pnlMain.Controls.Add(this.m_pnlUpper);
			this.m_pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.m_pnlMain.Location = new System.Drawing.Point(0, 0);
			this.m_pnlMain.Name = "m_pnlMain";
			this.m_pnlMain.Size = new System.Drawing.Size(1254, 679);
			this.m_pnlMain.TabIndex = 0;
			// 
			// m_pnlLower
			// 
			this.m_pnlLower.Controls.Add(this.m_pnlTracks);
			this.m_pnlLower.Dock = System.Windows.Forms.DockStyle.Fill;
			this.m_pnlLower.Location = new System.Drawing.Point(0, 160);
			this.m_pnlLower.Name = "m_pnlLower";
			this.m_pnlLower.Size = new System.Drawing.Size(1254, 519);
			this.m_pnlLower.TabIndex = 1;
			// 
			// m_pnlUpper
			// 
			this.m_pnlUpper.Controls.Add(this.m_pnlPlayers);
			this.m_pnlUpper.Controls.Add(this.m_chkAlbum);
			this.m_pnlUpper.Controls.Add(this.m_lblPlaylistDetails);
			this.m_pnlUpper.Controls.Add(this.m_chkArtist);
			this.m_pnlUpper.Controls.Add(this.m_btnMetadata);
			this.m_pnlUpper.Controls.Add(this.m_chkTitle);
			this.m_pnlUpper.Controls.Add(this.m_btnCompact);
			this.m_pnlUpper.Controls.Add(this.m_chkGenre);
			this.m_pnlUpper.Controls.Add(this.m_lblResultsInfo);
			this.m_pnlUpper.Controls.Add(this.m_chkYear);
			this.m_pnlUpper.Controls.Add(this.m_btnMenu);
			this.m_pnlUpper.Controls.Add(this.m_txtSearch);
			this.m_pnlUpper.Controls.Add(this.m_btnSearch);
			this.m_pnlUpper.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_pnlUpper.Location = new System.Drawing.Point(0, 0);
			this.m_pnlUpper.Name = "m_pnlUpper";
			this.m_pnlUpper.Size = new System.Drawing.Size(1254, 160);
			this.m_pnlUpper.TabIndex = 0;
			// 
			// m_pnlPlayers
			// 
			this.m_pnlPlayers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
						| System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_pnlPlayers.Controls.Add(this.m_pnlPlayer1);
			this.m_pnlPlayers.Location = new System.Drawing.Point(318, 8);
			this.m_pnlPlayers.Name = "m_pnlPlayers";
			this.m_pnlPlayers.Size = new System.Drawing.Size(924, 145);
			this.m_pnlPlayers.TabIndex = 3;
			// 
			// m_pnlPlayer1
			// 
			this.m_pnlPlayer1.AllowDrop = true;
			this.m_pnlPlayer1.AutoSize = true;
			this.m_pnlPlayer1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.m_pnlPlayer1.Balance = 500;
			this.m_pnlPlayer1.Current = null;
			this.m_pnlPlayer1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.m_pnlPlayer1.Location = new System.Drawing.Point(0, 0);
			this.m_pnlPlayer1.MainForm = null;
			this.m_pnlPlayer1.Muted = false;
			this.m_pnlPlayer1.Name = "m_pnlPlayer1";
			this.m_pnlPlayer1.Size = new System.Drawing.Size(924, 145);
			this.m_pnlPlayer1.TabIndex = 12;
			this.m_pnlPlayer1.Volume = 1000;
			// 
			// m_lblPlaylistDetails
			// 
			this.m_lblPlaylistDetails.AutoSize = true;
			this.m_lblPlaylistDetails.Location = new System.Drawing.Point(9, 140);
			this.m_lblPlaylistDetails.Name = "m_lblPlaylistDetails";
			this.m_lblPlaylistDetails.Size = new System.Drawing.Size(0, 13);
			this.m_lblPlaylistDetails.TabIndex = 11;
			// 
			// m_btnMetadata
			// 
			this.m_btnMetadata.Location = new System.Drawing.Point(133, 12);
			this.m_btnMetadata.Name = "m_btnMetadata";
			this.m_btnMetadata.Size = new System.Drawing.Size(75, 23);
			this.m_btnMetadata.TabIndex = 1;
			this.m_btnMetadata.Text = "Metadata";
			this.m_btnMetadata.UseVisualStyleBackColor = true;
			this.m_btnMetadata.Click += new System.EventHandler(this.m_btnMetadata_Click);
			// 
			// m_btnCompact
			// 
			this.m_btnCompact.Location = new System.Drawing.Point(214, 12);
			this.m_btnCompact.Name = "m_btnCompact";
			this.m_btnCompact.Size = new System.Drawing.Size(75, 23);
			this.m_btnCompact.TabIndex = 2;
			this.m_btnCompact.Text = "Compact";
			this.m_btnCompact.UseVisualStyleBackColor = true;
			this.m_btnCompact.Click += new System.EventHandler(this.m_btnCompact_Click);
			// 
			// m_chkGenre
			// 
			this.m_chkGenre.AutoSize = true;
			this.m_chkGenre.Location = new System.Drawing.Point(180, 89);
			this.m_chkGenre.Name = "m_chkGenre";
			this.m_chkGenre.Size = new System.Drawing.Size(55, 17);
			this.m_chkGenre.TabIndex = 8;
			this.m_chkGenre.Text = "Genre";
			this.m_chkGenre.UseVisualStyleBackColor = true;
			this.m_chkGenre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.m_txtSearch_KeyPress);
			// 
			// m_chkYear
			// 
			this.m_chkYear.AutoSize = true;
			this.m_chkYear.Location = new System.Drawing.Point(241, 89);
			this.m_chkYear.Name = "m_chkYear";
			this.m_chkYear.Size = new System.Drawing.Size(48, 17);
			this.m_chkYear.TabIndex = 9;
			this.m_chkYear.Text = "Year";
			this.m_chkYear.UseVisualStyleBackColor = true;
			this.m_chkYear.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.m_txtSearch_KeyPress);
			// 
			// FrmMain
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.ClientSize = new System.Drawing.Size(1254, 679);
			this.Controls.Add(this.m_pnlMain);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "FrmMain";
			this.Text = "MP3 Player";
			this.Load += new System.EventHandler(this.FrmMain_Load);
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmMain_FormClosing);
			this.m_pnlTracks.ResumeLayout(false);
			this.m_pnlPlaylist.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.m_pbAlbumArt)).EndInit();
			this.m_pnlMain.ResumeLayout(false);
			this.m_pnlLower.ResumeLayout(false);
			this.m_pnlUpper.ResumeLayout(false);
			this.m_pnlUpper.PerformLayout();
			this.m_pnlPlayers.ResumeLayout(false);
			this.m_pnlPlayers.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button m_btnMenu;
		private System.Windows.Forms.ListView m_lvLibrary;
		private System.Windows.Forms.Button m_btnSearch;
		private System.Windows.Forms.TextBox m_txtSearch;
		private System.Windows.Forms.CheckBox m_chkArtist;
		private System.Windows.Forms.CheckBox m_chkAlbum;
		private System.Windows.Forms.CheckBox m_chkTitle;
		private System.Windows.Forms.ColumnHeader m_chArtist;
		private System.Windows.Forms.ColumnHeader m_chAlbum;
		private System.Windows.Forms.ColumnHeader m_chTitle;
		private System.Windows.Forms.ColumnHeader m_chTrack;
		private System.Windows.Forms.ColumnHeader m_chYear;
		private System.Windows.Forms.ColumnHeader m_chFilename;
		private System.Windows.Forms.ColumnHeader m_chBitrate;
		private System.Windows.Forms.ColumnHeader m_chDuration;
		private System.Windows.Forms.Panel m_pnlTracks;
		private System.Windows.Forms.Splitter m_splTracks;
		private System.Windows.Forms.ListView m_lvPlaylist;
		private System.Windows.Forms.ColumnHeader m_chArtistPlaylist;
		private System.Windows.Forms.ColumnHeader m_chAlbumPlaylist;
		private System.Windows.Forms.ColumnHeader m_chTitlePlaylist;
		private System.Windows.Forms.ColumnHeader m_chTrackPlaylist;
		private System.Windows.Forms.ColumnHeader m_chYearPlaylist;
		private System.Windows.Forms.ColumnHeader m_chBitratePlaylist;
		private System.Windows.Forms.ColumnHeader m_chTimePlaylist;
		private System.Windows.Forms.ColumnHeader m_chFilenamePlaylist;
		private System.Windows.Forms.Label m_lblResultsInfo;
		private System.Windows.Forms.PictureBox m_pbAlbumArt;
		private System.Windows.Forms.Panel m_pnlPlaylist;
		private System.Windows.Forms.Splitter m_splPlaylist;
		private System.Windows.Forms.Panel m_pnlMain;
		private System.Windows.Forms.Button m_btnCompact;
		private System.Windows.Forms.Button m_btnMetadata;
		private System.Windows.Forms.ColumnHeader m_chNumber;
		private System.Windows.Forms.Label m_lblPlaylistDetails;
		private System.Windows.Forms.CheckBox m_chkYear;
		private System.Windows.Forms.CheckBox m_chkGenre;
		private PnlPlayer m_pnlPlayer1;
		private System.Windows.Forms.Panel m_pnlUpper;
		private System.Windows.Forms.Panel m_pnlPlayers;
		private System.Windows.Forms.Panel m_pnlLower;
	}
}

