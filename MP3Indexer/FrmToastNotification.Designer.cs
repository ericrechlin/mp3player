namespace MP3Player
{
	partial class FrmToastNotification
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
			this.m_pbAlbumArt = new System.Windows.Forms.PictureBox();
			this.m_pnlTrackInfo = new System.Windows.Forms.Panel();
			this.m_lblTitle = new System.Windows.Forms.Label();
			this.m_lblAlbum = new System.Windows.Forms.Label();
			this.m_lblArtist = new System.Windows.Forms.Label();
			this.m_lblTime = new System.Windows.Forms.Label();
			this.m_lblTrack = new System.Windows.Forms.Label();
			this.m_lblYear = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.m_pbAlbumArt)).BeginInit();
			this.m_pnlTrackInfo.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_pbAlbumArt
			// 
			this.m_pbAlbumArt.Dock = System.Windows.Forms.DockStyle.Fill;
			this.m_pbAlbumArt.Location = new System.Drawing.Point(0, 0);
			this.m_pbAlbumArt.Name = "m_pbAlbumArt";
			this.m_pbAlbumArt.Size = new System.Drawing.Size(198, 198);
			this.m_pbAlbumArt.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
			this.m_pbAlbumArt.TabIndex = 0;
			this.m_pbAlbumArt.TabStop = false;
			this.m_pbAlbumArt.Click += new System.EventHandler(this.FrmToastNotification_Click);
			// 
			// m_pnlTrackInfo
			// 
			this.m_pnlTrackInfo.Controls.Add(this.m_lblYear);
			this.m_pnlTrackInfo.Controls.Add(this.m_lblTrack);
			this.m_pnlTrackInfo.Controls.Add(this.m_lblTime);
			this.m_pnlTrackInfo.Controls.Add(this.m_lblTitle);
			this.m_pnlTrackInfo.Controls.Add(this.m_lblAlbum);
			this.m_pnlTrackInfo.Controls.Add(this.m_lblArtist);
			this.m_pnlTrackInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.m_pnlTrackInfo.Location = new System.Drawing.Point(0, 198);
			this.m_pnlTrackInfo.Name = "m_pnlTrackInfo";
			this.m_pnlTrackInfo.Size = new System.Drawing.Size(198, 65);
			this.m_pnlTrackInfo.TabIndex = 1;
			// 
			// m_lblTitle
			// 
			this.m_lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_lblTitle.AutoEllipsis = true;
			this.m_lblTitle.Location = new System.Drawing.Point(0, 34);
			this.m_lblTitle.Name = "m_lblTitle";
			this.m_lblTitle.Size = new System.Drawing.Size(200, 15);
			this.m_lblTitle.TabIndex = 2;
			this.m_lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.m_lblTitle.Click += new System.EventHandler(this.FrmToastNotification_Click);
			// 
			// m_lblAlbum
			// 
			this.m_lblAlbum.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_lblAlbum.AutoEllipsis = true;
			this.m_lblAlbum.Location = new System.Drawing.Point(0, 19);
			this.m_lblAlbum.Name = "m_lblAlbum";
			this.m_lblAlbum.Size = new System.Drawing.Size(200, 15);
			this.m_lblAlbum.TabIndex = 1;
			this.m_lblAlbum.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.m_lblAlbum.Click += new System.EventHandler(this.FrmToastNotification_Click);
			// 
			// m_lblArtist
			// 
			this.m_lblArtist.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_lblArtist.AutoEllipsis = true;
			this.m_lblArtist.Location = new System.Drawing.Point(0, 4);
			this.m_lblArtist.Name = "m_lblArtist";
			this.m_lblArtist.Size = new System.Drawing.Size(200, 15);
			this.m_lblArtist.TabIndex = 0;
			this.m_lblArtist.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.m_lblArtist.Click += new System.EventHandler(this.FrmToastNotification_Click);
			// 
			// m_lblTime
			// 
			this.m_lblTime.AutoEllipsis = true;
			this.m_lblTime.Location = new System.Drawing.Point(0, 49);
			this.m_lblTime.Name = "m_lblTime";
			this.m_lblTime.Size = new System.Drawing.Size(54, 15);
			this.m_lblTime.TabIndex = 3;
			this.m_lblTime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// m_lblTrack
			// 
			this.m_lblTrack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_lblTrack.AutoEllipsis = true;
			this.m_lblTrack.Location = new System.Drawing.Point(141, 49);
			this.m_lblTrack.Name = "m_lblTrack";
			this.m_lblTrack.Size = new System.Drawing.Size(54, 15);
			this.m_lblTrack.TabIndex = 4;
			this.m_lblTrack.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// m_lblYear
			// 
			this.m_lblYear.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.m_lblYear.AutoEllipsis = true;
			this.m_lblYear.Location = new System.Drawing.Point(72, 49);
			this.m_lblYear.Name = "m_lblYear";
			this.m_lblYear.Size = new System.Drawing.Size(54, 15);
			this.m_lblYear.TabIndex = 5;
			this.m_lblYear.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// FrmToastNotification
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.ClientSize = new System.Drawing.Size(198, 263);
			this.ControlBox = false;
			this.Controls.Add(this.m_pbAlbumArt);
			this.Controls.Add(this.m_pnlTrackInfo);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "FrmToastNotification";
			this.ShowInTaskbar = false;
			this.VisibleChanged += new System.EventHandler(this.FrmToastNotification_VisibleChanged);
			this.Click += new System.EventHandler(this.FrmToastNotification_Click);
			((System.ComponentModel.ISupportInitialize)(this.m_pbAlbumArt)).EndInit();
			this.m_pnlTrackInfo.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.PictureBox m_pbAlbumArt;
		private System.Windows.Forms.Panel m_pnlTrackInfo;
		private System.Windows.Forms.Label m_lblArtist;
		private System.Windows.Forms.Label m_lblTitle;
		private System.Windows.Forms.Label m_lblAlbum;
		private System.Windows.Forms.Label m_lblYear;
		private System.Windows.Forms.Label m_lblTrack;
		private System.Windows.Forms.Label m_lblTime;
	}
}