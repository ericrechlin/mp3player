namespace MP3Player
{
	partial class PnlPlayer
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
			this.m_gbxCurrentlyPlaying = new System.Windows.Forms.GroupBox();
			this.m_chkMute = new System.Windows.Forms.CheckBox();
			this.m_pnlBalance = new System.Windows.Forms.Panel();
			this.m_trkBalance = new System.Windows.Forms.TrackBar();
			this.m_lblBalance = new System.Windows.Forms.Label();
			this.m_pnlVolume = new System.Windows.Forms.Panel();
			this.m_trkVolume = new System.Windows.Forms.TrackBar();
			this.m_lblVolume = new System.Windows.Forms.Label();
			this.m_btnPrevious = new System.Windows.Forms.Button();
			this.m_lblBitrate = new System.Windows.Forms.Label();
			this.m_lblTime = new System.Windows.Forms.Label();
			this.m_lblDuration = new System.Windows.Forms.Label();
			this.m_trkSeekBar = new System.Windows.Forms.TrackBar();
			this.m_btnShowFolder = new System.Windows.Forms.Button();
			this.m_btnNext = new System.Windows.Forms.Button();
			this.m_btnStop = new System.Windows.Forms.Button();
			this.m_btnPause = new System.Windows.Forms.Button();
			this.m_btnPlay = new System.Windows.Forms.Button();
			this.m_txtFileName = new System.Windows.Forms.TextBox();
			this.m_gbxCurrentlyPlaying.SuspendLayout();
			this.m_pnlBalance.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.m_trkBalance)).BeginInit();
			this.m_pnlVolume.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.m_trkVolume)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.m_trkSeekBar)).BeginInit();
			this.SuspendLayout();
			// 
			// m_gbxCurrentlyPlaying
			// 
			this.m_gbxCurrentlyPlaying.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
						| System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_chkMute);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_pnlBalance);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_pnlVolume);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_btnPrevious);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_lblBitrate);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_lblTime);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_lblDuration);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_trkSeekBar);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_btnShowFolder);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_btnNext);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_btnStop);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_btnPause);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_btnPlay);
			this.m_gbxCurrentlyPlaying.Controls.Add(this.m_txtFileName);
			this.m_gbxCurrentlyPlaying.Location = new System.Drawing.Point(0, 0);
			this.m_gbxCurrentlyPlaying.Name = "m_gbxCurrentlyPlaying";
			this.m_gbxCurrentlyPlaying.Size = new System.Drawing.Size(946, 132);
			this.m_gbxCurrentlyPlaying.TabIndex = 1;
			this.m_gbxCurrentlyPlaying.TabStop = false;
			this.m_gbxCurrentlyPlaying.Text = "Currently Playing";
			// 
			// m_chkMute
			// 
			this.m_chkMute.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_chkMute.Appearance = System.Windows.Forms.Appearance.Button;
			this.m_chkMute.Location = new System.Drawing.Point(504, 102);
			this.m_chkMute.Name = "m_chkMute";
			this.m_chkMute.Size = new System.Drawing.Size(40, 23);
			this.m_chkMute.TabIndex = 12;
			this.m_chkMute.Text = "Mute";
			this.m_chkMute.UseVisualStyleBackColor = true;
			this.m_chkMute.CheckedChanged += new System.EventHandler(this.m_chkMute_CheckedChanged);
			// 
			// m_pnlBalance
			// 
			this.m_pnlBalance.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_pnlBalance.Controls.Add(this.m_trkBalance);
			this.m_pnlBalance.Controls.Add(this.m_lblBalance);
			this.m_pnlBalance.Location = new System.Drawing.Point(552, 102);
			this.m_pnlBalance.Name = "m_pnlBalance";
			this.m_pnlBalance.Size = new System.Drawing.Size(184, 28);
			this.m_pnlBalance.TabIndex = 13;
			// 
			// m_trkBalance
			// 
			this.m_trkBalance.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_trkBalance.LargeChange = 100;
			this.m_trkBalance.Location = new System.Drawing.Point(45, 0);
			this.m_trkBalance.Maximum = 1000;
			this.m_trkBalance.Name = "m_trkBalance";
			this.m_trkBalance.Size = new System.Drawing.Size(139, 45);
			this.m_trkBalance.SmallChange = 10;
			this.m_trkBalance.TabIndex = 1;
			this.m_trkBalance.TickFrequency = 50;
			this.m_trkBalance.Value = 500;
			this.m_trkBalance.Scroll += new System.EventHandler(this.m_trkBalance_Scroll);
			this.m_trkBalance.MouseDown += new System.Windows.Forms.MouseEventHandler(this.m_trkBalance_MouseDown);
			// 
			// m_lblBalance
			// 
			this.m_lblBalance.AutoSize = true;
			this.m_lblBalance.Location = new System.Drawing.Point(0, 3);
			this.m_lblBalance.Name = "m_lblBalance";
			this.m_lblBalance.Size = new System.Drawing.Size(49, 13);
			this.m_lblBalance.TabIndex = 0;
			this.m_lblBalance.Text = "Balance:";
			// 
			// m_pnlVolume
			// 
			this.m_pnlVolume.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_pnlVolume.Controls.Add(this.m_trkVolume);
			this.m_pnlVolume.Controls.Add(this.m_lblVolume);
			this.m_pnlVolume.Location = new System.Drawing.Point(311, 102);
			this.m_pnlVolume.Name = "m_pnlVolume";
			this.m_pnlVolume.Size = new System.Drawing.Size(184, 28);
			this.m_pnlVolume.TabIndex = 11;
			// 
			// m_trkVolume
			// 
			this.m_trkVolume.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_trkVolume.LargeChange = 100;
			this.m_trkVolume.Location = new System.Drawing.Point(43, 0);
			this.m_trkVolume.Maximum = 1000;
			this.m_trkVolume.Name = "m_trkVolume";
			this.m_trkVolume.Size = new System.Drawing.Size(139, 45);
			this.m_trkVolume.SmallChange = 10;
			this.m_trkVolume.TabIndex = 1;
			this.m_trkVolume.TickFrequency = 50;
			this.m_trkVolume.Value = 1000;
			this.m_trkVolume.ValueChanged += new System.EventHandler(this.m_trkVolume_ValueChanged);
			this.m_trkVolume.Scroll += new System.EventHandler(this.m_trkVolume_Scroll);
			this.m_trkVolume.MouseDown += new System.Windows.Forms.MouseEventHandler(this.m_trkVolume_MouseDown);
			// 
			// m_lblVolume
			// 
			this.m_lblVolume.AutoSize = true;
			this.m_lblVolume.Location = new System.Drawing.Point(1, 3);
			this.m_lblVolume.Name = "m_lblVolume";
			this.m_lblVolume.Size = new System.Drawing.Size(45, 13);
			this.m_lblVolume.TabIndex = 0;
			this.m_lblVolume.Text = "Volume:";
			// 
			// m_btnPrevious
			// 
			this.m_btnPrevious.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnPrevious.BackgroundImage = global::MP3Player.Properties.Resources.previous_gray;
			this.m_btnPrevious.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.m_btnPrevious.Enabled = false;
			this.m_btnPrevious.Location = new System.Drawing.Point(168, 103);
			this.m_btnPrevious.Name = "m_btnPrevious";
			this.m_btnPrevious.Size = new System.Drawing.Size(48, 24);
			this.m_btnPrevious.TabIndex = 9;
			this.m_btnPrevious.UseVisualStyleBackColor = true;
			this.m_btnPrevious.Click += new System.EventHandler(this.m_btnPrevious_Click);
			// 
			// m_lblBitrate
			// 
			this.m_lblBitrate.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.m_lblBitrate.AutoSize = true;
			this.m_lblBitrate.Location = new System.Drawing.Point(456, 77);
			this.m_lblBitrate.Name = "m_lblBitrate";
			this.m_lblBitrate.Size = new System.Drawing.Size(39, 13);
			this.m_lblBitrate.TabIndex = 4;
			this.m_lblBitrate.Text = "0 kbps";
			// 
			// m_lblTime
			// 
			this.m_lblTime.AutoSize = true;
			this.m_lblTime.Location = new System.Drawing.Point(6, 77);
			this.m_lblTime.Name = "m_lblTime";
			this.m_lblTime.Size = new System.Drawing.Size(28, 13);
			this.m_lblTime.TabIndex = 3;
			this.m_lblTime.Text = "0:00";
			// 
			// m_lblDuration
			// 
			this.m_lblDuration.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_lblDuration.AutoSize = true;
			this.m_lblDuration.Location = new System.Drawing.Point(911, 77);
			this.m_lblDuration.Name = "m_lblDuration";
			this.m_lblDuration.Size = new System.Drawing.Size(28, 13);
			this.m_lblDuration.TabIndex = 5;
			this.m_lblDuration.Text = "0:00";
			// 
			// m_trkSeekBar
			// 
			this.m_trkSeekBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_trkSeekBar.LargeChange = 5000;
			this.m_trkSeekBar.Location = new System.Drawing.Point(6, 45);
			this.m_trkSeekBar.Name = "m_trkSeekBar";
			this.m_trkSeekBar.Size = new System.Drawing.Size(934, 45);
			this.m_trkSeekBar.SmallChange = 1000;
			this.m_trkSeekBar.TabIndex = 2;
			this.m_trkSeekBar.TickFrequency = 1000;
			this.m_trkSeekBar.ValueChanged += new System.EventHandler(this.m_trkSeekBar_ValueChanged);
			this.m_trkSeekBar.Scroll += new System.EventHandler(this.m_trkSeekBar_Scroll);
			this.m_trkSeekBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.m_trkSeekBar_MouseDown);
			this.m_trkSeekBar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.m_trkSeekBar_MouseMove);
			// 
			// m_btnShowFolder
			// 
			this.m_btnShowFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnShowFolder.Enabled = false;
			this.m_btnShowFolder.Location = new System.Drawing.Point(857, 19);
			this.m_btnShowFolder.Name = "m_btnShowFolder";
			this.m_btnShowFolder.Size = new System.Drawing.Size(83, 23);
			this.m_btnShowFolder.TabIndex = 1;
			this.m_btnShowFolder.Text = "Show Folder";
			this.m_btnShowFolder.UseVisualStyleBackColor = true;
			this.m_btnShowFolder.Click += new System.EventHandler(this.m_btnShowFolder_Click);
			// 
			// m_btnNext
			// 
			this.m_btnNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnNext.BackgroundImage = global::MP3Player.Properties.Resources.next_gray;
			this.m_btnNext.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.m_btnNext.Enabled = false;
			this.m_btnNext.Location = new System.Drawing.Point(222, 103);
			this.m_btnNext.Name = "m_btnNext";
			this.m_btnNext.Size = new System.Drawing.Size(48, 24);
			this.m_btnNext.TabIndex = 10;
			this.m_btnNext.UseVisualStyleBackColor = true;
			this.m_btnNext.Click += new System.EventHandler(this.m_btnNext_Click);
			// 
			// m_btnStop
			// 
			this.m_btnStop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnStop.BackgroundImage = global::MP3Player.Properties.Resources.stop_gray;
			this.m_btnStop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.m_btnStop.Enabled = false;
			this.m_btnStop.Location = new System.Drawing.Point(114, 103);
			this.m_btnStop.Name = "m_btnStop";
			this.m_btnStop.Size = new System.Drawing.Size(48, 24);
			this.m_btnStop.TabIndex = 8;
			this.m_btnStop.UseVisualStyleBackColor = true;
			this.m_btnStop.Click += new System.EventHandler(this.m_btnStop_Click);
			// 
			// m_btnPause
			// 
			this.m_btnPause.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnPause.BackgroundImage = global::MP3Player.Properties.Resources.pause_gray;
			this.m_btnPause.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.m_btnPause.Enabled = false;
			this.m_btnPause.Location = new System.Drawing.Point(60, 103);
			this.m_btnPause.Name = "m_btnPause";
			this.m_btnPause.Size = new System.Drawing.Size(48, 24);
			this.m_btnPause.TabIndex = 7;
			this.m_btnPause.UseVisualStyleBackColor = true;
			this.m_btnPause.Click += new System.EventHandler(this.m_btnPause_Click);
			// 
			// m_btnPlay
			// 
			this.m_btnPlay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnPlay.BackgroundImage = global::MP3Player.Properties.Resources.play_gray;
			this.m_btnPlay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.m_btnPlay.Enabled = false;
			this.m_btnPlay.Location = new System.Drawing.Point(6, 103);
			this.m_btnPlay.Name = "m_btnPlay";
			this.m_btnPlay.Size = new System.Drawing.Size(48, 24);
			this.m_btnPlay.TabIndex = 6;
			this.m_btnPlay.UseVisualStyleBackColor = true;
			this.m_btnPlay.Click += new System.EventHandler(this.m_btnPlay_Click);
			// 
			// m_txtFileName
			// 
			this.m_txtFileName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtFileName.Location = new System.Drawing.Point(6, 19);
			this.m_txtFileName.Name = "m_txtFileName";
			this.m_txtFileName.ReadOnly = true;
			this.m_txtFileName.Size = new System.Drawing.Size(845, 20);
			this.m_txtFileName.TabIndex = 0;
			// 
			// PnlPlayer
			// 
			this.AllowDrop = true;
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.AutoSize = true;
			this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.Controls.Add(this.m_gbxCurrentlyPlaying);
			this.Name = "PnlPlayer";
			this.Size = new System.Drawing.Size(946, 132);
			this.DragDrop += new System.Windows.Forms.DragEventHandler(this.PnlPlayer_DragDrop);
			this.DragEnter += new System.Windows.Forms.DragEventHandler(this.PnlPlayer_DragEnter);
			this.m_gbxCurrentlyPlaying.ResumeLayout(false);
			this.m_gbxCurrentlyPlaying.PerformLayout();
			this.m_pnlBalance.ResumeLayout(false);
			this.m_pnlBalance.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.m_trkBalance)).EndInit();
			this.m_pnlVolume.ResumeLayout(false);
			this.m_pnlVolume.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.m_trkVolume)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.m_trkSeekBar)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox m_gbxCurrentlyPlaying;
		private System.Windows.Forms.Panel m_pnlBalance;
		private System.Windows.Forms.TrackBar m_trkBalance;
		private System.Windows.Forms.Label m_lblBalance;
		private System.Windows.Forms.Panel m_pnlVolume;
		private System.Windows.Forms.TrackBar m_trkVolume;
		private System.Windows.Forms.Label m_lblVolume;
		private System.Windows.Forms.Label m_lblBitrate;
		private System.Windows.Forms.Label m_lblTime;
		private System.Windows.Forms.Label m_lblDuration;
		private System.Windows.Forms.TrackBar m_trkSeekBar;
		private System.Windows.Forms.Button m_btnShowFolder;
		private System.Windows.Forms.TextBox m_txtFileName;
		private System.Windows.Forms.CheckBox m_chkMute;
		private System.Windows.Forms.Button m_btnPrevious;
		private System.Windows.Forms.Button m_btnNext;
		private System.Windows.Forms.Button m_btnStop;
		private System.Windows.Forms.Button m_btnPause;
		private System.Windows.Forms.Button m_btnPlay;
	}
}
