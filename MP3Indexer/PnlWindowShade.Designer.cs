namespace MP3Player
{
	partial class PnlWindowShade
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PnlWindowShade));
			this.m_pnlMenu = new System.Windows.Forms.Panel();
			this.m_pnlResizer = new System.Windows.Forms.Panel();
			this.m_pnlExit = new System.Windows.Forms.Panel();
			this.m_pnlRestore = new System.Windows.Forms.Panel();
			this.m_pnlMaximize = new System.Windows.Forms.Panel();
			this.m_pnlMinimize = new System.Windows.Forms.Panel();
			this.m_pnlTrackInfo = new System.Windows.Forms.Panel();
			this.m_lblTrackTime = new System.Windows.Forms.Label();
			this.m_lblTrackInfo = new System.Windows.Forms.Label();
			this.m_pnlPrevious = new System.Windows.Forms.Panel();
			this.m_pnlPlay = new System.Windows.Forms.Panel();
			this.m_pnlPause = new System.Windows.Forms.Panel();
			this.m_pnlStop = new System.Windows.Forms.Panel();
			this.m_pnlNext = new System.Windows.Forms.Panel();
			this.m_pnlVol = new System.Windows.Forms.Panel();
			this.m_pnlTrackInfo.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_pnlMenu
			// 
			this.m_pnlMenu.BackgroundImage = global::MP3Player.Properties.Resources.left;
			this.m_pnlMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.m_pnlMenu.Location = new System.Drawing.Point(0, 0);
			this.m_pnlMenu.Name = "m_pnlMenu";
			this.m_pnlMenu.Size = new System.Drawing.Size(19, 18);
			this.m_pnlMenu.TabIndex = 0;
			this.m_pnlMenu.MouseLeave += new System.EventHandler(this.m_pnlMenu_MouseLeave);
			this.m_pnlMenu.Click += new System.EventHandler(this.m_pnlMenu_Click);
			this.m_pnlMenu.MouseEnter += new System.EventHandler(this.m_pnlMenu_MouseEnter);
			// 
			// m_pnlResizer
			// 
			this.m_pnlResizer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_pnlResizer.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("m_pnlResizer.BackgroundImage")));
			this.m_pnlResizer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.m_pnlResizer.Location = new System.Drawing.Point(431, 0);
			this.m_pnlResizer.Name = "m_pnlResizer";
			this.m_pnlResizer.Size = new System.Drawing.Size(5, 18);
			this.m_pnlResizer.TabIndex = 4;
			this.m_pnlResizer.MouseLeave += new System.EventHandler(this.m_pnlResizer_MouseLeave);
			this.m_pnlResizer.MouseMove += new System.Windows.Forms.MouseEventHandler(this.m_pnlResizer_MouseMove);
			this.m_pnlResizer.MouseDown += new System.Windows.Forms.MouseEventHandler(this.m_pnlResizer_MouseDown);
			this.m_pnlResizer.MouseUp += new System.Windows.Forms.MouseEventHandler(this.m_pnlResizer_MouseUp);
			this.m_pnlResizer.MouseEnter += new System.EventHandler(this.m_pnlResizer_MouseEnter);
			// 
			// m_pnlExit
			// 
			this.m_pnlExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_pnlExit.BackgroundImage = global::MP3Player.Properties.Resources.exit;
			this.m_pnlExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.m_pnlExit.Location = new System.Drawing.Point(412, 0);
			this.m_pnlExit.Name = "m_pnlExit";
			this.m_pnlExit.Size = new System.Drawing.Size(19, 18);
			this.m_pnlExit.TabIndex = 1;
			this.m_pnlExit.MouseLeave += new System.EventHandler(this.m_pnlExit_MouseLeave);
			this.m_pnlExit.Click += new System.EventHandler(this.m_pnlExit_Click);
			this.m_pnlExit.MouseEnter += new System.EventHandler(this.m_pnlExit_MouseEnter);
			// 
			// m_pnlRestore
			// 
			this.m_pnlRestore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_pnlRestore.BackgroundImage = global::MP3Player.Properties.Resources.restore;
			this.m_pnlRestore.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.m_pnlRestore.Location = new System.Drawing.Point(393, 0);
			this.m_pnlRestore.Name = "m_pnlRestore";
			this.m_pnlRestore.Size = new System.Drawing.Size(19, 18);
			this.m_pnlRestore.TabIndex = 2;
			this.m_pnlRestore.MouseLeave += new System.EventHandler(this.m_pnlRestore_MouseLeave);
			this.m_pnlRestore.Click += new System.EventHandler(this.m_pnlRestore_Click);
			this.m_pnlRestore.MouseEnter += new System.EventHandler(this.m_pnlRestore_MouseEnter);
			// 
			// m_pnlMaximize
			// 
			this.m_pnlMaximize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_pnlMaximize.BackgroundImage = global::MP3Player.Properties.Resources.maximize;
			this.m_pnlMaximize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.m_pnlMaximize.Location = new System.Drawing.Point(374, 0);
			this.m_pnlMaximize.Name = "m_pnlMaximize";
			this.m_pnlMaximize.Size = new System.Drawing.Size(19, 18);
			this.m_pnlMaximize.TabIndex = 5;
			this.m_pnlMaximize.MouseLeave += new System.EventHandler(this.m_pnlMaximize_MouseLeave);
			this.m_pnlMaximize.Click += new System.EventHandler(this.m_pnlMaximize_Click);
			this.m_pnlMaximize.MouseEnter += new System.EventHandler(this.m_pnlMaximize_MouseEnter);
			// 
			// m_pnlMinimize
			// 
			this.m_pnlMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_pnlMinimize.BackgroundImage = global::MP3Player.Properties.Resources.minimize;
			this.m_pnlMinimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.m_pnlMinimize.Location = new System.Drawing.Point(355, 0);
			this.m_pnlMinimize.Name = "m_pnlMinimize";
			this.m_pnlMinimize.Size = new System.Drawing.Size(19, 18);
			this.m_pnlMinimize.TabIndex = 6;
			this.m_pnlMinimize.MouseLeave += new System.EventHandler(this.m_pnlMinimize_MouseLeave);
			this.m_pnlMinimize.Click += new System.EventHandler(this.m_pnlMinimize_Click);
			this.m_pnlMinimize.MouseEnter += new System.EventHandler(this.m_pnlMinimize_MouseEnter);
			// 
			// m_pnlTrackInfo
			// 
			this.m_pnlTrackInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_pnlTrackInfo.BackColor = System.Drawing.Color.Black;
			this.m_pnlTrackInfo.Controls.Add(this.m_lblTrackTime);
			this.m_pnlTrackInfo.Controls.Add(this.m_lblTrackInfo);
			this.m_pnlTrackInfo.Location = new System.Drawing.Point(134, 2);
			this.m_pnlTrackInfo.Name = "m_pnlTrackInfo";
			this.m_pnlTrackInfo.Size = new System.Drawing.Size(220, 14);
			this.m_pnlTrackInfo.TabIndex = 7;
			this.m_pnlTrackInfo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PnlWindowShade_MouseDown);
			// 
			// m_lblTrackTime
			// 
			this.m_lblTrackTime.AutoSize = true;
			this.m_lblTrackTime.Location = new System.Drawing.Point(0, 0);
			this.m_lblTrackTime.Name = "m_lblTrackTime";
			this.m_lblTrackTime.Size = new System.Drawing.Size(0, 13);
			this.m_lblTrackTime.TabIndex = 1;
			this.m_lblTrackTime.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PnlWindowShade_MouseDown);
			this.m_lblTrackTime.MouseUp += new System.Windows.Forms.MouseEventHandler(this.m_lblTrackTime_MouseUp);
			// 
			// m_lblTrackInfo
			// 
			this.m_lblTrackInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_lblTrackInfo.AutoSize = true;
			this.m_lblTrackInfo.Location = new System.Drawing.Point(214, 0);
			this.m_lblTrackInfo.Name = "m_lblTrackInfo";
			this.m_lblTrackInfo.Size = new System.Drawing.Size(0, 13);
			this.m_lblTrackInfo.TabIndex = 0;
			this.m_lblTrackInfo.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.m_lblTrackInfo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PnlWindowShade_MouseDown);
			// 
			// m_pnlPrevious
			// 
			this.m_pnlPrevious.BackgroundImage = global::MP3Player.Properties.Resources.previous;
			this.m_pnlPrevious.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.m_pnlPrevious.Location = new System.Drawing.Point(36, 0);
			this.m_pnlPrevious.Name = "m_pnlPrevious";
			this.m_pnlPrevious.Size = new System.Drawing.Size(14, 18);
			this.m_pnlPrevious.TabIndex = 8;
			this.m_pnlPrevious.MouseLeave += new System.EventHandler(this.m_pnlPrevious_MouseLeave);
			this.m_pnlPrevious.Click += new System.EventHandler(this.m_pnlPrevious_Click);
			this.m_pnlPrevious.MouseEnter += new System.EventHandler(this.m_pnlPrevious_MouseEnter);
			// 
			// m_pnlPlay
			// 
			this.m_pnlPlay.BackgroundImage = global::MP3Player.Properties.Resources.play;
			this.m_pnlPlay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.m_pnlPlay.Location = new System.Drawing.Point(50, 0);
			this.m_pnlPlay.Name = "m_pnlPlay";
			this.m_pnlPlay.Size = new System.Drawing.Size(12, 18);
			this.m_pnlPlay.TabIndex = 9;
			this.m_pnlPlay.MouseLeave += new System.EventHandler(this.m_pnlPlay_MouseLeave);
			this.m_pnlPlay.Click += new System.EventHandler(this.m_pnlPlay_Click);
			this.m_pnlPlay.MouseEnter += new System.EventHandler(this.m_pnlPlay_MouseEnter);
			// 
			// m_pnlPause
			// 
			this.m_pnlPause.BackgroundImage = global::MP3Player.Properties.Resources.pause;
			this.m_pnlPause.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.m_pnlPause.Location = new System.Drawing.Point(62, 0);
			this.m_pnlPause.Name = "m_pnlPause";
			this.m_pnlPause.Size = new System.Drawing.Size(12, 18);
			this.m_pnlPause.TabIndex = 10;
			this.m_pnlPause.MouseLeave += new System.EventHandler(this.m_pnlPause_MouseLeave);
			this.m_pnlPause.Click += new System.EventHandler(this.m_pnlPause_Click);
			this.m_pnlPause.MouseEnter += new System.EventHandler(this.m_pnlPause_MouseEnter);
			// 
			// m_pnlStop
			// 
			this.m_pnlStop.BackgroundImage = global::MP3Player.Properties.Resources.stop;
			this.m_pnlStop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.m_pnlStop.Location = new System.Drawing.Point(74, 0);
			this.m_pnlStop.Name = "m_pnlStop";
			this.m_pnlStop.Size = new System.Drawing.Size(15, 18);
			this.m_pnlStop.TabIndex = 11;
			this.m_pnlStop.MouseLeave += new System.EventHandler(this.m_pnlStop_MouseLeave);
			this.m_pnlStop.Click += new System.EventHandler(this.m_pnlStop_Click);
			this.m_pnlStop.MouseEnter += new System.EventHandler(this.m_pnlStop_MouseEnter);
			// 
			// m_pnlNext
			// 
			this.m_pnlNext.BackgroundImage = global::MP3Player.Properties.Resources.next;
			this.m_pnlNext.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.m_pnlNext.Location = new System.Drawing.Point(89, 0);
			this.m_pnlNext.Name = "m_pnlNext";
			this.m_pnlNext.Size = new System.Drawing.Size(14, 18);
			this.m_pnlNext.TabIndex = 12;
			this.m_pnlNext.MouseLeave += new System.EventHandler(this.m_pnlNext_MouseLeave);
			this.m_pnlNext.Click += new System.EventHandler(this.m_pnlNext_Click);
			this.m_pnlNext.MouseEnter += new System.EventHandler(this.m_pnlNext_MouseEnter);
			// 
			// m_pnlVol
			// 
			this.m_pnlVol.BackgroundImage = global::MP3Player.Properties.Resources.vol;
			this.m_pnlVol.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.m_pnlVol.Location = new System.Drawing.Point(115, 0);
			this.m_pnlVol.Name = "m_pnlVol";
			this.m_pnlVol.Size = new System.Drawing.Size(12, 18);
			this.m_pnlVol.TabIndex = 13;
			this.m_pnlVol.MouseLeave += new System.EventHandler(this.m_pnlVol_MouseLeave);
			this.m_pnlVol.Click += new System.EventHandler(this.m_pnlVol_Click);
			this.m_pnlVol.MouseEnter += new System.EventHandler(this.m_pnlVol_MouseEnter);
			// 
			// PnlWindowShade
			// 
			this.AllowDrop = true;
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.BackgroundImage = global::MP3Player.Properties.Resources.background;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.Controls.Add(this.m_pnlVol);
			this.Controls.Add(this.m_pnlNext);
			this.Controls.Add(this.m_pnlStop);
			this.Controls.Add(this.m_pnlPause);
			this.Controls.Add(this.m_pnlPlay);
			this.Controls.Add(this.m_pnlPrevious);
			this.Controls.Add(this.m_pnlTrackInfo);
			this.Controls.Add(this.m_pnlMinimize);
			this.Controls.Add(this.m_pnlMaximize);
			this.Controls.Add(this.m_pnlRestore);
			this.Controls.Add(this.m_pnlExit);
			this.Controls.Add(this.m_pnlResizer);
			this.Controls.Add(this.m_pnlMenu);
			this.MinimumSize = new System.Drawing.Size(200, 0);
			this.Name = "PnlWindowShade";
			this.Size = new System.Drawing.Size(436, 18);
			this.VisibleChanged += new System.EventHandler(this.PnlWindowShade_VisibleChanged);
			this.DragDrop += new System.Windows.Forms.DragEventHandler(this.PnlWindowShade_DragDrop);
			this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PnlWindowShade_MouseDown);
			this.DragEnter += new System.Windows.Forms.DragEventHandler(this.PnlWindowShade_DragEnter);
			this.m_pnlTrackInfo.ResumeLayout(false);
			this.m_pnlTrackInfo.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel m_pnlMenu;
		private System.Windows.Forms.Panel m_pnlResizer;
		private System.Windows.Forms.Panel m_pnlExit;
		private System.Windows.Forms.Panel m_pnlRestore;
		private System.Windows.Forms.Panel m_pnlMaximize;
		private System.Windows.Forms.Panel m_pnlMinimize;
		private System.Windows.Forms.Panel m_pnlTrackInfo;
		private System.Windows.Forms.Label m_lblTrackInfo;
		private System.Windows.Forms.Panel m_pnlPrevious;
		private System.Windows.Forms.Panel m_pnlPlay;
		private System.Windows.Forms.Panel m_pnlPause;
		private System.Windows.Forms.Panel m_pnlStop;
		private System.Windows.Forms.Panel m_pnlNext;
		private System.Windows.Forms.Label m_lblTrackTime;
		private System.Windows.Forms.Panel m_pnlVol;
	}
}
