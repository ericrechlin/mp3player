namespace MP3Player
{
	partial class FrmMetadata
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
			this.m_tabsMain = new System.Windows.Forms.TabControl();
			this.m_tbpBasic = new System.Windows.Forms.TabPage();
			this.m_pnlBasic = new MP3Player.FrmMetadata.PnlNoFlicker();
			this.m_lblPerformer = new System.Windows.Forms.Label();
			this.m_txtPerformer = new System.Windows.Forms.TextBox();
			this.m_btnSave = new System.Windows.Forms.Button();
			this.m_txtComments = new System.Windows.Forms.TextBox();
			this.m_lblTrackOf = new System.Windows.Forms.Label();
			this.m_lblTitle = new System.Windows.Forms.Label();
			this.m_txtTrackCount = new System.Windows.Forms.TextBox();
			this.m_lblFilename = new System.Windows.Forms.Label();
			this.m_txtFileName = new System.Windows.Forms.TextBox();
			this.m_lblArtist = new System.Windows.Forms.Label();
			this.m_cbxGenre = new System.Windows.Forms.ComboBox();
			this.m_txtTrack = new System.Windows.Forms.TextBox();
			this.m_txtTitle = new System.Windows.Forms.TextBox();
			this.m_lblAlbum = new System.Windows.Forms.Label();
			this.m_lblGenre = new System.Windows.Forms.Label();
			this.m_lblAlbumArtist = new System.Windows.Forms.Label();
			this.m_txtArtist = new System.Windows.Forms.TextBox();
			this.m_txtYear = new System.Windows.Forms.TextBox();
			this.m_lblTrack = new System.Windows.Forms.Label();
			this.m_lblYear = new System.Windows.Forms.Label();
			this.m_txtAlbum = new System.Windows.Forms.TextBox();
			this.m_txtAlbumArtist = new System.Windows.Forms.TextBox();
			this.m_lblComments = new System.Windows.Forms.Label();
			this.m_tbpAlbumArt = new System.Windows.Forms.TabPage();
			this.m_pbAlbumArt = new System.Windows.Forms.PictureBox();
			this.m_tbpAdvanced = new System.Windows.Forms.TabPage();
			this.m_btnShowFolder = new System.Windows.Forms.Button();
			this.m_btnRename = new System.Windows.Forms.Button();
			this.m_btnDelete = new System.Windows.Forms.Button();
			this.m_txtChannels = new System.Windows.Forms.TextBox();
			this.m_lblChannels = new System.Windows.Forms.Label();
			this.m_txtLastPlayed = new System.Windows.Forms.TextBox();
			this.m_txtSampleRate = new System.Windows.Forms.TextBox();
			this.m_lblLastPlayed = new System.Windows.Forms.Label();
			this.m_lblSampleRate = new System.Windows.Forms.Label();
			this.m_txtRename = new System.Windows.Forms.TextBox();
			this.m_txtFileSize = new System.Windows.Forms.TextBox();
			this.m_txtTimestamp = new System.Windows.Forms.TextBox();
			this.m_txtUniqueID = new System.Windows.Forms.TextBox();
			this.m_txtDuration = new System.Windows.Forms.TextBox();
			this.m_lblRename = new System.Windows.Forms.Label();
			this.m_lblDuration = new System.Windows.Forms.Label();
			this.m_lblFileSize = new System.Windows.Forms.Label();
			this.m_txtPlays = new System.Windows.Forms.TextBox();
			this.m_lblTimestamp = new System.Windows.Forms.Label();
			this.m_lblUniqueID = new System.Windows.Forms.Label();
			this.m_lblPlays = new System.Windows.Forms.Label();
			this.m_txtBitRate = new System.Windows.Forms.TextBox();
			this.m_lblBitRate = new System.Windows.Forms.Label();
			this.m_txtCodec = new System.Windows.Forms.TextBox();
			this.m_lblCodec = new System.Windows.Forms.Label();
			this.m_btnRefresh = new System.Windows.Forms.Button();
			this.m_btnNext = new System.Windows.Forms.Button();
			this.m_btnPrevious = new System.Windows.Forms.Button();
			this.m_btnClose = new System.Windows.Forms.Button();
			this.m_tabsMain.SuspendLayout();
			this.m_tbpBasic.SuspendLayout();
			this.m_pnlBasic.SuspendLayout();
			this.m_tbpAlbumArt.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.m_pbAlbumArt)).BeginInit();
			this.m_tbpAdvanced.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_tabsMain
			// 
			this.m_tabsMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
						| System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_tabsMain.Controls.Add(this.m_tbpBasic);
			this.m_tabsMain.Controls.Add(this.m_tbpAlbumArt);
			this.m_tabsMain.Controls.Add(this.m_tbpAdvanced);
			this.m_tabsMain.Location = new System.Drawing.Point(4, 4);
			this.m_tabsMain.Name = "m_tabsMain";
			this.m_tabsMain.SelectedIndex = 0;
			this.m_tabsMain.Size = new System.Drawing.Size(625, 354);
			this.m_tabsMain.TabIndex = 0;
			// 
			// m_tbpBasic
			// 
			this.m_tbpBasic.Controls.Add(this.m_pnlBasic);
			this.m_tbpBasic.Location = new System.Drawing.Point(4, 22);
			this.m_tbpBasic.Name = "m_tbpBasic";
			this.m_tbpBasic.Padding = new System.Windows.Forms.Padding(3);
			this.m_tbpBasic.Size = new System.Drawing.Size(617, 328);
			this.m_tbpBasic.TabIndex = 0;
			this.m_tbpBasic.Text = "Basic Information";
			this.m_tbpBasic.UseVisualStyleBackColor = true;
			// 
			// m_pnlBasic
			// 
			this.m_pnlBasic.Controls.Add(this.m_lblPerformer);
			this.m_pnlBasic.Controls.Add(this.m_txtPerformer);
			this.m_pnlBasic.Controls.Add(this.m_btnSave);
			this.m_pnlBasic.Controls.Add(this.m_txtComments);
			this.m_pnlBasic.Controls.Add(this.m_lblTrackOf);
			this.m_pnlBasic.Controls.Add(this.m_lblTitle);
			this.m_pnlBasic.Controls.Add(this.m_txtTrackCount);
			this.m_pnlBasic.Controls.Add(this.m_lblFilename);
			this.m_pnlBasic.Controls.Add(this.m_txtFileName);
			this.m_pnlBasic.Controls.Add(this.m_lblArtist);
			this.m_pnlBasic.Controls.Add(this.m_cbxGenre);
			this.m_pnlBasic.Controls.Add(this.m_txtTrack);
			this.m_pnlBasic.Controls.Add(this.m_txtTitle);
			this.m_pnlBasic.Controls.Add(this.m_lblAlbum);
			this.m_pnlBasic.Controls.Add(this.m_lblGenre);
			this.m_pnlBasic.Controls.Add(this.m_lblAlbumArtist);
			this.m_pnlBasic.Controls.Add(this.m_txtArtist);
			this.m_pnlBasic.Controls.Add(this.m_txtYear);
			this.m_pnlBasic.Controls.Add(this.m_lblTrack);
			this.m_pnlBasic.Controls.Add(this.m_lblYear);
			this.m_pnlBasic.Controls.Add(this.m_txtAlbum);
			this.m_pnlBasic.Controls.Add(this.m_txtAlbumArtist);
			this.m_pnlBasic.Controls.Add(this.m_lblComments);
			this.m_pnlBasic.Dock = System.Windows.Forms.DockStyle.Fill;
			this.m_pnlBasic.Location = new System.Drawing.Point(3, 3);
			this.m_pnlBasic.Name = "m_pnlBasic";
			this.m_pnlBasic.Size = new System.Drawing.Size(611, 322);
			this.m_pnlBasic.TabIndex = 22;
			// 
			// m_lblPerformer
			// 
			this.m_lblPerformer.AutoSize = true;
			this.m_lblPerformer.Location = new System.Drawing.Point(14, 138);
			this.m_lblPerformer.Name = "m_lblPerformer";
			this.m_lblPerformer.Size = new System.Drawing.Size(55, 13);
			this.m_lblPerformer.TabIndex = 22;
			this.m_lblPerformer.Text = "Performer:";
			// 
			// m_txtPerformer
			// 
			this.m_txtPerformer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtPerformer.Location = new System.Drawing.Point(75, 135);
			this.m_txtPerformer.Name = "m_txtPerformer";
			this.m_txtPerformer.Size = new System.Drawing.Size(534, 20);
			this.m_txtPerformer.TabIndex = 23;
			// 
			// m_btnSave
			// 
			this.m_btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnSave.Location = new System.Drawing.Point(7, 297);
			this.m_btnSave.Name = "m_btnSave";
			this.m_btnSave.Size = new System.Drawing.Size(62, 23);
			this.m_btnSave.TabIndex = 21;
			this.m_btnSave.Text = "Save";
			this.m_btnSave.UseVisualStyleBackColor = true;
			this.m_btnSave.Click += new System.EventHandler(this.m_btnSave_Click);
			// 
			// m_txtComments
			// 
			this.m_txtComments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
						| System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtComments.Location = new System.Drawing.Point(75, 187);
			this.m_txtComments.Multiline = true;
			this.m_txtComments.Name = "m_txtComments";
			this.m_txtComments.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.m_txtComments.Size = new System.Drawing.Size(534, 133);
			this.m_txtComments.TabIndex = 19;
			// 
			// m_lblTrackOf
			// 
			this.m_lblTrackOf.AutoSize = true;
			this.m_lblTrackOf.Location = new System.Drawing.Point(228, 164);
			this.m_lblTrackOf.Name = "m_lblTrackOf";
			this.m_lblTrackOf.Size = new System.Drawing.Size(12, 13);
			this.m_lblTrackOf.TabIndex = 14;
			this.m_lblTrackOf.Text = "/";
			// 
			// m_lblTitle
			// 
			this.m_lblTitle.AutoSize = true;
			this.m_lblTitle.Location = new System.Drawing.Point(39, 34);
			this.m_lblTitle.Name = "m_lblTitle";
			this.m_lblTitle.Size = new System.Drawing.Size(30, 13);
			this.m_lblTitle.TabIndex = 2;
			this.m_lblTitle.Text = "Title:";
			// 
			// m_txtTrackCount
			// 
			this.m_txtTrackCount.Location = new System.Drawing.Point(244, 161);
			this.m_txtTrackCount.Name = "m_txtTrackCount";
			this.m_txtTrackCount.Size = new System.Drawing.Size(32, 20);
			this.m_txtTrackCount.TabIndex = 15;
			// 
			// m_lblFilename
			// 
			this.m_lblFilename.AutoSize = true;
			this.m_lblFilename.Location = new System.Drawing.Point(17, 8);
			this.m_lblFilename.Name = "m_lblFilename";
			this.m_lblFilename.Size = new System.Drawing.Size(52, 13);
			this.m_lblFilename.TabIndex = 0;
			this.m_lblFilename.Text = "Filename:";
			// 
			// m_txtFileName
			// 
			this.m_txtFileName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtFileName.Location = new System.Drawing.Point(75, 5);
			this.m_txtFileName.Name = "m_txtFileName";
			this.m_txtFileName.ReadOnly = true;
			this.m_txtFileName.Size = new System.Drawing.Size(534, 20);
			this.m_txtFileName.TabIndex = 1;
			// 
			// m_lblArtist
			// 
			this.m_lblArtist.AutoSize = true;
			this.m_lblArtist.Location = new System.Drawing.Point(36, 60);
			this.m_lblArtist.Name = "m_lblArtist";
			this.m_lblArtist.Size = new System.Drawing.Size(33, 13);
			this.m_lblArtist.TabIndex = 4;
			this.m_lblArtist.Text = "Artist:";
			// 
			// m_cbxGenre
			// 
			this.m_cbxGenre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_cbxGenre.FormattingEnabled = true;
			this.m_cbxGenre.Location = new System.Drawing.Point(337, 160);
			this.m_cbxGenre.Name = "m_cbxGenre";
			this.m_cbxGenre.Size = new System.Drawing.Size(272, 21);
			this.m_cbxGenre.TabIndex = 17;
			// 
			// m_txtTrack
			// 
			this.m_txtTrack.Location = new System.Drawing.Point(193, 161);
			this.m_txtTrack.Name = "m_txtTrack";
			this.m_txtTrack.Size = new System.Drawing.Size(32, 20);
			this.m_txtTrack.TabIndex = 13;
			// 
			// m_txtTitle
			// 
			this.m_txtTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtTitle.Location = new System.Drawing.Point(75, 31);
			this.m_txtTitle.Name = "m_txtTitle";
			this.m_txtTitle.Size = new System.Drawing.Size(534, 20);
			this.m_txtTitle.TabIndex = 3;
			// 
			// m_lblAlbum
			// 
			this.m_lblAlbum.AutoSize = true;
			this.m_lblAlbum.Location = new System.Drawing.Point(30, 86);
			this.m_lblAlbum.Name = "m_lblAlbum";
			this.m_lblAlbum.Size = new System.Drawing.Size(39, 13);
			this.m_lblAlbum.TabIndex = 6;
			this.m_lblAlbum.Text = "Album:";
			// 
			// m_lblGenre
			// 
			this.m_lblGenre.AutoSize = true;
			this.m_lblGenre.Location = new System.Drawing.Point(292, 164);
			this.m_lblGenre.Name = "m_lblGenre";
			this.m_lblGenre.Size = new System.Drawing.Size(39, 13);
			this.m_lblGenre.TabIndex = 16;
			this.m_lblGenre.Text = "Genre:";
			// 
			// m_lblAlbumArtist
			// 
			this.m_lblAlbumArtist.AutoSize = true;
			this.m_lblAlbumArtist.Location = new System.Drawing.Point(4, 112);
			this.m_lblAlbumArtist.Name = "m_lblAlbumArtist";
			this.m_lblAlbumArtist.Size = new System.Drawing.Size(65, 13);
			this.m_lblAlbumArtist.TabIndex = 8;
			this.m_lblAlbumArtist.Text = "Album Artist:";
			// 
			// m_txtArtist
			// 
			this.m_txtArtist.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtArtist.Location = new System.Drawing.Point(75, 57);
			this.m_txtArtist.Name = "m_txtArtist";
			this.m_txtArtist.Size = new System.Drawing.Size(534, 20);
			this.m_txtArtist.TabIndex = 5;
			// 
			// m_txtYear
			// 
			this.m_txtYear.Location = new System.Drawing.Point(75, 161);
			this.m_txtYear.Name = "m_txtYear";
			this.m_txtYear.Size = new System.Drawing.Size(64, 20);
			this.m_txtYear.TabIndex = 11;
			// 
			// m_lblTrack
			// 
			this.m_lblTrack.AutoSize = true;
			this.m_lblTrack.Location = new System.Drawing.Point(149, 164);
			this.m_lblTrack.Name = "m_lblTrack";
			this.m_lblTrack.Size = new System.Drawing.Size(38, 13);
			this.m_lblTrack.TabIndex = 12;
			this.m_lblTrack.Text = "Track:";
			// 
			// m_lblYear
			// 
			this.m_lblYear.AutoSize = true;
			this.m_lblYear.Location = new System.Drawing.Point(37, 164);
			this.m_lblYear.Name = "m_lblYear";
			this.m_lblYear.Size = new System.Drawing.Size(32, 13);
			this.m_lblYear.TabIndex = 10;
			this.m_lblYear.Text = "Year:";
			// 
			// m_txtAlbum
			// 
			this.m_txtAlbum.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtAlbum.Location = new System.Drawing.Point(75, 83);
			this.m_txtAlbum.Name = "m_txtAlbum";
			this.m_txtAlbum.Size = new System.Drawing.Size(534, 20);
			this.m_txtAlbum.TabIndex = 7;
			// 
			// m_txtAlbumArtist
			// 
			this.m_txtAlbumArtist.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtAlbumArtist.Location = new System.Drawing.Point(75, 109);
			this.m_txtAlbumArtist.Name = "m_txtAlbumArtist";
			this.m_txtAlbumArtist.Size = new System.Drawing.Size(534, 20);
			this.m_txtAlbumArtist.TabIndex = 9;
			// 
			// m_lblComments
			// 
			this.m_lblComments.AutoSize = true;
			this.m_lblComments.Location = new System.Drawing.Point(10, 190);
			this.m_lblComments.Name = "m_lblComments";
			this.m_lblComments.Size = new System.Drawing.Size(59, 13);
			this.m_lblComments.TabIndex = 18;
			this.m_lblComments.Text = "Comments:";
			// 
			// m_tbpAlbumArt
			// 
			this.m_tbpAlbumArt.Controls.Add(this.m_pbAlbumArt);
			this.m_tbpAlbumArt.Location = new System.Drawing.Point(4, 22);
			this.m_tbpAlbumArt.Name = "m_tbpAlbumArt";
			this.m_tbpAlbumArt.Padding = new System.Windows.Forms.Padding(3);
			this.m_tbpAlbumArt.Size = new System.Drawing.Size(617, 328);
			this.m_tbpAlbumArt.TabIndex = 1;
			this.m_tbpAlbumArt.Text = "Album Art";
			this.m_tbpAlbumArt.UseVisualStyleBackColor = true;
			// 
			// m_pbAlbumArt
			// 
			this.m_pbAlbumArt.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
						| System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_pbAlbumArt.Location = new System.Drawing.Point(6, 6);
			this.m_pbAlbumArt.Name = "m_pbAlbumArt";
			this.m_pbAlbumArt.Size = new System.Drawing.Size(605, 316);
			this.m_pbAlbumArt.TabIndex = 0;
			this.m_pbAlbumArt.TabStop = false;
			this.m_pbAlbumArt.SizeChanged += new System.EventHandler(this.m_pbAlbumArt_SizeChanged);
			// 
			// m_tbpAdvanced
			// 
			this.m_tbpAdvanced.Controls.Add(this.m_btnShowFolder);
			this.m_tbpAdvanced.Controls.Add(this.m_btnRename);
			this.m_tbpAdvanced.Controls.Add(this.m_btnDelete);
			this.m_tbpAdvanced.Controls.Add(this.m_txtChannels);
			this.m_tbpAdvanced.Controls.Add(this.m_lblChannels);
			this.m_tbpAdvanced.Controls.Add(this.m_txtLastPlayed);
			this.m_tbpAdvanced.Controls.Add(this.m_txtSampleRate);
			this.m_tbpAdvanced.Controls.Add(this.m_lblLastPlayed);
			this.m_tbpAdvanced.Controls.Add(this.m_lblSampleRate);
			this.m_tbpAdvanced.Controls.Add(this.m_txtRename);
			this.m_tbpAdvanced.Controls.Add(this.m_txtFileSize);
			this.m_tbpAdvanced.Controls.Add(this.m_txtTimestamp);
			this.m_tbpAdvanced.Controls.Add(this.m_txtUniqueID);
			this.m_tbpAdvanced.Controls.Add(this.m_txtDuration);
			this.m_tbpAdvanced.Controls.Add(this.m_lblRename);
			this.m_tbpAdvanced.Controls.Add(this.m_lblDuration);
			this.m_tbpAdvanced.Controls.Add(this.m_lblFileSize);
			this.m_tbpAdvanced.Controls.Add(this.m_txtPlays);
			this.m_tbpAdvanced.Controls.Add(this.m_lblTimestamp);
			this.m_tbpAdvanced.Controls.Add(this.m_lblUniqueID);
			this.m_tbpAdvanced.Controls.Add(this.m_lblPlays);
			this.m_tbpAdvanced.Controls.Add(this.m_txtBitRate);
			this.m_tbpAdvanced.Controls.Add(this.m_lblBitRate);
			this.m_tbpAdvanced.Controls.Add(this.m_txtCodec);
			this.m_tbpAdvanced.Controls.Add(this.m_lblCodec);
			this.m_tbpAdvanced.Location = new System.Drawing.Point(4, 22);
			this.m_tbpAdvanced.Name = "m_tbpAdvanced";
			this.m_tbpAdvanced.Size = new System.Drawing.Size(617, 328);
			this.m_tbpAdvanced.TabIndex = 2;
			this.m_tbpAdvanced.Text = "Advanced Information";
			this.m_tbpAdvanced.UseVisualStyleBackColor = true;
			// 
			// m_btnShowFolder
			// 
			this.m_btnShowFolder.Location = new System.Drawing.Point(158, 214);
			this.m_btnShowFolder.Name = "m_btnShowFolder";
			this.m_btnShowFolder.Size = new System.Drawing.Size(140, 23);
			this.m_btnShowFolder.TabIndex = 18;
			this.m_btnShowFolder.Text = "Show Containing Folder";
			this.m_btnShowFolder.UseVisualStyleBackColor = true;
			this.m_btnShowFolder.Click += new System.EventHandler(this.m_btnShowFolder_Click);
			// 
			// m_btnRename
			// 
			this.m_btnRename.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnRename.Location = new System.Drawing.Point(536, 188);
			this.m_btnRename.Name = "m_btnRename";
			this.m_btnRename.Size = new System.Drawing.Size(75, 20);
			this.m_btnRename.TabIndex = 18;
			this.m_btnRename.Text = "Rename";
			this.m_btnRename.UseVisualStyleBackColor = true;
			this.m_btnRename.Click += new System.EventHandler(this.m_btnRename_Click);
			// 
			// m_btnDelete
			// 
			this.m_btnDelete.Location = new System.Drawing.Point(77, 214);
			this.m_btnDelete.Name = "m_btnDelete";
			this.m_btnDelete.Size = new System.Drawing.Size(75, 23);
			this.m_btnDelete.TabIndex = 18;
			this.m_btnDelete.Text = "Delete File";
			this.m_btnDelete.UseVisualStyleBackColor = true;
			this.m_btnDelete.Click += new System.EventHandler(this.m_btnDelete_Click);
			// 
			// m_txtChannels
			// 
			this.m_txtChannels.Location = new System.Drawing.Point(428, 32);
			this.m_txtChannels.Name = "m_txtChannels";
			this.m_txtChannels.ReadOnly = true;
			this.m_txtChannels.Size = new System.Drawing.Size(32, 20);
			this.m_txtChannels.TabIndex = 7;
			// 
			// m_lblChannels
			// 
			this.m_lblChannels.AutoSize = true;
			this.m_lblChannels.Location = new System.Drawing.Point(368, 35);
			this.m_lblChannels.Name = "m_lblChannels";
			this.m_lblChannels.Size = new System.Drawing.Size(54, 13);
			this.m_lblChannels.TabIndex = 6;
			this.m_lblChannels.Text = "Channels:";
			// 
			// m_txtLastPlayed
			// 
			this.m_txtLastPlayed.Location = new System.Drawing.Point(217, 84);
			this.m_txtLastPlayed.Name = "m_txtLastPlayed";
			this.m_txtLastPlayed.ReadOnly = true;
			this.m_txtLastPlayed.Size = new System.Drawing.Size(130, 20);
			this.m_txtLastPlayed.TabIndex = 13;
			// 
			// m_txtSampleRate
			// 
			this.m_txtSampleRate.Location = new System.Drawing.Point(269, 32);
			this.m_txtSampleRate.Name = "m_txtSampleRate";
			this.m_txtSampleRate.ReadOnly = true;
			this.m_txtSampleRate.Size = new System.Drawing.Size(78, 20);
			this.m_txtSampleRate.TabIndex = 5;
			// 
			// m_lblLastPlayed
			// 
			this.m_lblLastPlayed.AutoSize = true;
			this.m_lblLastPlayed.Location = new System.Drawing.Point(146, 87);
			this.m_lblLastPlayed.Name = "m_lblLastPlayed";
			this.m_lblLastPlayed.Size = new System.Drawing.Size(65, 13);
			this.m_lblLastPlayed.TabIndex = 12;
			this.m_lblLastPlayed.Text = "Last Played:";
			// 
			// m_lblSampleRate
			// 
			this.m_lblSampleRate.AutoSize = true;
			this.m_lblSampleRate.Location = new System.Drawing.Point(192, 35);
			this.m_lblSampleRate.Name = "m_lblSampleRate";
			this.m_lblSampleRate.Size = new System.Drawing.Size(71, 13);
			this.m_lblSampleRate.TabIndex = 4;
			this.m_lblSampleRate.Text = "Sample Rate:";
			// 
			// m_txtRename
			// 
			this.m_txtRename.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtRename.Location = new System.Drawing.Point(77, 188);
			this.m_txtRename.Name = "m_txtRename";
			this.m_txtRename.Size = new System.Drawing.Size(452, 20);
			this.m_txtRename.TabIndex = 17;
			// 
			// m_txtFileSize
			// 
			this.m_txtFileSize.Location = new System.Drawing.Point(77, 162);
			this.m_txtFileSize.Name = "m_txtFileSize";
			this.m_txtFileSize.ReadOnly = true;
			this.m_txtFileSize.Size = new System.Drawing.Size(270, 20);
			this.m_txtFileSize.TabIndex = 17;
			// 
			// m_txtTimestamp
			// 
			this.m_txtTimestamp.Location = new System.Drawing.Point(77, 136);
			this.m_txtTimestamp.Name = "m_txtTimestamp";
			this.m_txtTimestamp.ReadOnly = true;
			this.m_txtTimestamp.Size = new System.Drawing.Size(270, 20);
			this.m_txtTimestamp.TabIndex = 17;
			// 
			// m_txtUniqueID
			// 
			this.m_txtUniqueID.Location = new System.Drawing.Point(77, 110);
			this.m_txtUniqueID.Name = "m_txtUniqueID";
			this.m_txtUniqueID.ReadOnly = true;
			this.m_txtUniqueID.Size = new System.Drawing.Size(270, 20);
			this.m_txtUniqueID.TabIndex = 15;
			// 
			// m_txtDuration
			// 
			this.m_txtDuration.Location = new System.Drawing.Point(77, 58);
			this.m_txtDuration.Name = "m_txtDuration";
			this.m_txtDuration.ReadOnly = true;
			this.m_txtDuration.Size = new System.Drawing.Size(270, 20);
			this.m_txtDuration.TabIndex = 9;
			// 
			// m_lblRename
			// 
			this.m_lblRename.AutoSize = true;
			this.m_lblRename.Location = new System.Drawing.Point(2, 191);
			this.m_lblRename.Name = "m_lblRename";
			this.m_lblRename.Size = new System.Drawing.Size(69, 13);
			this.m_lblRename.TabIndex = 16;
			this.m_lblRename.Text = "Rename File:";
			// 
			// m_lblDuration
			// 
			this.m_lblDuration.AutoSize = true;
			this.m_lblDuration.Location = new System.Drawing.Point(21, 61);
			this.m_lblDuration.Name = "m_lblDuration";
			this.m_lblDuration.Size = new System.Drawing.Size(50, 13);
			this.m_lblDuration.TabIndex = 8;
			this.m_lblDuration.Text = "Duration:";
			// 
			// m_lblFileSize
			// 
			this.m_lblFileSize.AutoSize = true;
			this.m_lblFileSize.Location = new System.Drawing.Point(22, 165);
			this.m_lblFileSize.Name = "m_lblFileSize";
			this.m_lblFileSize.Size = new System.Drawing.Size(49, 13);
			this.m_lblFileSize.TabIndex = 16;
			this.m_lblFileSize.Text = "File Size:";
			// 
			// m_txtPlays
			// 
			this.m_txtPlays.Location = new System.Drawing.Point(77, 84);
			this.m_txtPlays.Name = "m_txtPlays";
			this.m_txtPlays.ReadOnly = true;
			this.m_txtPlays.Size = new System.Drawing.Size(53, 20);
			this.m_txtPlays.TabIndex = 11;
			// 
			// m_lblTimestamp
			// 
			this.m_lblTimestamp.AutoSize = true;
			this.m_lblTimestamp.Location = new System.Drawing.Point(10, 139);
			this.m_lblTimestamp.Name = "m_lblTimestamp";
			this.m_lblTimestamp.Size = new System.Drawing.Size(61, 13);
			this.m_lblTimestamp.TabIndex = 16;
			this.m_lblTimestamp.Text = "Timestamp:";
			// 
			// m_lblUniqueID
			// 
			this.m_lblUniqueID.AutoSize = true;
			this.m_lblUniqueID.Location = new System.Drawing.Point(13, 113);
			this.m_lblUniqueID.Name = "m_lblUniqueID";
			this.m_lblUniqueID.Size = new System.Drawing.Size(58, 13);
			this.m_lblUniqueID.TabIndex = 14;
			this.m_lblUniqueID.Text = "Unique ID:";
			// 
			// m_lblPlays
			// 
			this.m_lblPlays.AutoSize = true;
			this.m_lblPlays.Location = new System.Drawing.Point(36, 87);
			this.m_lblPlays.Name = "m_lblPlays";
			this.m_lblPlays.Size = new System.Drawing.Size(35, 13);
			this.m_lblPlays.TabIndex = 10;
			this.m_lblPlays.Text = "Plays:";
			// 
			// m_txtBitRate
			// 
			this.m_txtBitRate.Location = new System.Drawing.Point(77, 32);
			this.m_txtBitRate.Name = "m_txtBitRate";
			this.m_txtBitRate.ReadOnly = true;
			this.m_txtBitRate.Size = new System.Drawing.Size(96, 20);
			this.m_txtBitRate.TabIndex = 3;
			// 
			// m_lblBitRate
			// 
			this.m_lblBitRate.AutoSize = true;
			this.m_lblBitRate.Location = new System.Drawing.Point(23, 35);
			this.m_lblBitRate.Name = "m_lblBitRate";
			this.m_lblBitRate.Size = new System.Drawing.Size(48, 13);
			this.m_lblBitRate.TabIndex = 2;
			this.m_lblBitRate.Text = "Bit Rate:";
			// 
			// m_txtCodec
			// 
			this.m_txtCodec.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtCodec.Location = new System.Drawing.Point(77, 6);
			this.m_txtCodec.Name = "m_txtCodec";
			this.m_txtCodec.ReadOnly = true;
			this.m_txtCodec.Size = new System.Drawing.Size(534, 20);
			this.m_txtCodec.TabIndex = 1;
			// 
			// m_lblCodec
			// 
			this.m_lblCodec.AutoSize = true;
			this.m_lblCodec.Location = new System.Drawing.Point(30, 9);
			this.m_lblCodec.Name = "m_lblCodec";
			this.m_lblCodec.Size = new System.Drawing.Size(41, 13);
			this.m_lblCodec.TabIndex = 0;
			this.m_lblCodec.Text = "Codec:";
			// 
			// m_btnRefresh
			// 
			this.m_btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnRefresh.Location = new System.Drawing.Point(507, 2);
			this.m_btnRefresh.Name = "m_btnRefresh";
			this.m_btnRefresh.Size = new System.Drawing.Size(56, 20);
			this.m_btnRefresh.TabIndex = 20;
			this.m_btnRefresh.Text = "Refresh";
			this.m_btnRefresh.UseVisualStyleBackColor = true;
			this.m_btnRefresh.Click += new System.EventHandler(this.m_btnRefresh_Click);
			// 
			// m_btnNext
			// 
			this.m_btnNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnNext.Location = new System.Drawing.Point(599, 2);
			this.m_btnNext.Name = "m_btnNext";
			this.m_btnNext.Size = new System.Drawing.Size(28, 20);
			this.m_btnNext.TabIndex = 2;
			this.m_btnNext.Text = ">";
			this.m_btnNext.UseVisualStyleBackColor = true;
			this.m_btnNext.Click += new System.EventHandler(this.m_btnNext_Click);
			// 
			// m_btnPrevious
			// 
			this.m_btnPrevious.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnPrevious.Location = new System.Drawing.Point(567, 2);
			this.m_btnPrevious.Name = "m_btnPrevious";
			this.m_btnPrevious.Size = new System.Drawing.Size(28, 20);
			this.m_btnPrevious.TabIndex = 1;
			this.m_btnPrevious.Text = "<";
			this.m_btnPrevious.UseVisualStyleBackColor = true;
			this.m_btnPrevious.Click += new System.EventHandler(this.m_btnPrevious_Click);
			// 
			// m_btnClose
			// 
			this.m_btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.m_btnClose.Location = new System.Drawing.Point(511, 2);
			this.m_btnClose.Name = "m_btnClose";
			this.m_btnClose.Size = new System.Drawing.Size(44, 20);
			this.m_btnClose.TabIndex = 22;
			this.m_btnClose.TabStop = false;
			this.m_btnClose.Text = "Close";
			this.m_btnClose.UseVisualStyleBackColor = true;
			this.m_btnClose.Click += new System.EventHandler(this.m_btnClose_Click);
			// 
			// FrmMetadata
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.CancelButton = this.m_btnClose;
			this.ClientSize = new System.Drawing.Size(632, 360);
			this.Controls.Add(this.m_btnRefresh);
			this.Controls.Add(this.m_btnClose);
			this.Controls.Add(this.m_btnPrevious);
			this.Controls.Add(this.m_btnNext);
			this.Controls.Add(this.m_tabsMain);
			this.MinimumSize = new System.Drawing.Size(497, 312);
			this.Name = "FrmMetadata";
			this.Text = "Track Metadata";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmMetadata_FormClosing);
			this.m_tabsMain.ResumeLayout(false);
			this.m_tbpBasic.ResumeLayout(false);
			this.m_pnlBasic.ResumeLayout(false);
			this.m_pnlBasic.PerformLayout();
			this.m_tbpAlbumArt.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.m_pbAlbumArt)).EndInit();
			this.m_tbpAdvanced.ResumeLayout(false);
			this.m_tbpAdvanced.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TabControl m_tabsMain;
		private System.Windows.Forms.TabPage m_tbpBasic;
		private System.Windows.Forms.TextBox m_txtFileName;
		private System.Windows.Forms.ComboBox m_cbxGenre;
		private System.Windows.Forms.TextBox m_txtTitle;
		private System.Windows.Forms.Label m_lblGenre;
		private System.Windows.Forms.TextBox m_txtArtist;
		private System.Windows.Forms.Label m_lblTrack;
		private System.Windows.Forms.TextBox m_txtAlbum;
		private System.Windows.Forms.Label m_lblComments;
		private System.Windows.Forms.TextBox m_txtAlbumArtist;
		private System.Windows.Forms.Label m_lblYear;
		private System.Windows.Forms.TextBox m_txtYear;
		private System.Windows.Forms.Label m_lblAlbumArtist;
		private System.Windows.Forms.TextBox m_txtComments;
		private System.Windows.Forms.Label m_lblAlbum;
		private System.Windows.Forms.TextBox m_txtTrack;
		private System.Windows.Forms.Label m_lblArtist;
		private System.Windows.Forms.Label m_lblFilename;
		private System.Windows.Forms.Label m_lblTitle;
		private System.Windows.Forms.TabPage m_tbpAlbumArt;
		private System.Windows.Forms.PictureBox m_pbAlbumArt;
		private System.Windows.Forms.TabPage m_tbpAdvanced;
		private System.Windows.Forms.Label m_lblTrackOf;
		private System.Windows.Forms.TextBox m_txtTrackCount;
		private System.Windows.Forms.Button m_btnRefresh;
		private System.Windows.Forms.Button m_btnSave;
		private System.Windows.Forms.TextBox m_txtChannels;
		private System.Windows.Forms.Label m_lblChannels;
		private System.Windows.Forms.TextBox m_txtSampleRate;
		private System.Windows.Forms.Label m_lblSampleRate;
		private System.Windows.Forms.TextBox m_txtBitRate;
		private System.Windows.Forms.Label m_lblBitRate;
		private System.Windows.Forms.TextBox m_txtCodec;
		private System.Windows.Forms.Label m_lblCodec;
		private System.Windows.Forms.TextBox m_txtDuration;
		private System.Windows.Forms.Label m_lblDuration;
		private System.Windows.Forms.TextBox m_txtLastPlayed;
		private System.Windows.Forms.Label m_lblLastPlayed;
		private System.Windows.Forms.TextBox m_txtPlays;
		private System.Windows.Forms.Label m_lblPlays;
		private System.Windows.Forms.TextBox m_txtUniqueID;
		private System.Windows.Forms.Label m_lblUniqueID;
		private System.Windows.Forms.Button m_btnNext;
		private System.Windows.Forms.Button m_btnPrevious;
		private System.Windows.Forms.TextBox m_txtTimestamp;
		private System.Windows.Forms.Label m_lblTimestamp;
		private System.Windows.Forms.Button m_btnClose;
		private System.Windows.Forms.Button m_btnDelete;
		private System.Windows.Forms.Button m_btnShowFolder;
		private System.Windows.Forms.TextBox m_txtFileSize;
		private System.Windows.Forms.Label m_lblFileSize;
		private System.Windows.Forms.Button m_btnRename;
		private System.Windows.Forms.TextBox m_txtRename;
		private System.Windows.Forms.Label m_lblRename;
		private PnlNoFlicker m_pnlBasic;
		private System.Windows.Forms.Label m_lblPerformer;
		private System.Windows.Forms.TextBox m_txtPerformer;

	}
}