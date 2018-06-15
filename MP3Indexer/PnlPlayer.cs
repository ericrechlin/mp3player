// Copyright 2013-2016 Eric Rechlin
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace MP3Player
{
	public partial class PnlPlayer : UserControl
	{
		private ListViewItem m_lviCurrent;
		private MediaInterface m_media;
		private FrmMain m_frmMain;
		private Timer m_tmrPlaying = new Timer();
		private TrackInfo m_trackInfo = new TrackInfo();
		private Image m_imgCurrent;
		private bool m_bInError = false;
		private ToolTip m_ttTrackTime = new ToolTip();
		private int m_nLastToolTipValue = 0;

		public event EventHandler Opened;
		public event EventHandler Playing;
		public event EventHandler Paused;
		public event EventHandler Stopped;
		public event EventHandler TrackTimeChanged;
		public event EventHandler FinishedTrack;

		public PnlPlayer()
		{
			InitializeComponent();

			m_tmrPlaying.Interval = 100;
			m_tmrPlaying.Tick += new EventHandler(m_tmrPlaying_Tick);

			m_ttTrackTime.AutoPopDelay = 3000;
			m_ttTrackTime.InitialDelay = 1000;
			m_ttTrackTime.ReshowDelay = 500;

			m_gbxCurrentlyPlaying.Dock = DockStyle.Fill;
		}

		/// <summary>
		/// Prevent the trackbar from flickering when resizing
		/// </summary>
		protected override CreateParams CreateParams
		{
			get
			{
				const int WS_EX_COMPOSITED = 0x02000000;
				CreateParams cp = base.CreateParams;
				cp.ExStyle |= WS_EX_COMPOSITED;
				return cp;
			}
		}

		public MediaInterface Media
		{
			get { return m_media; }
		}

		/// <summary>
		/// Gets or sets the current list view item.  Warning: Setting this is very dangerous; do not use it unless you know what you are doing.
		/// </summary>
		public ListViewItem Current
		{
			get { return m_lviCurrent; }
			set { m_lviCurrent = value; }
		}

		public FrmMain MainForm
		{
			get { return m_frmMain; }
			set
			{
				if (m_frmMain == null && value != null)
				{
					m_frmMain = value;

					this.MainForm.PlaylistChanged += new EventHandler(MainForm_PlaylistChanged);
				}
			}
		}

		public int TrackTime
		{
			get { return m_trkSeekBar.Value; }
		}

		public TrackInfo TrackInfo
		{
			get { return m_trackInfo; }
		}

		/// <summary>
		/// Opens and plays the media associated with the given list view item.
		/// </summary>
		/// <param name="item"></param>
		/// <returns></returns>
		public bool OpenMedia(ListViewItem item)
		{
			return OpenMedia(item, true);
		}

		/// <summary>
		/// Opens the media associated with the given list view item for playing.
		/// </summary>
		/// <param name="item"></param>
		/// <param name="bAutoStart"></param>
		/// <returns></returns>
		public bool OpenMedia(ListViewItem item, bool bAutoStart)
		{
			try
			{
				if (m_media != null)
				{
					if (m_media.IsPlaying)
					{
						Stop();
					}
				}

				if (m_lviCurrent != null)
				{
					m_lviCurrent.Font = new Font(m_lviCurrent.Font.FontFamily, m_lviCurrent.Font.Size, FontStyle.Regular);
				}

				m_lviCurrent = item;
				RefreshNextPreviousButtons();

				m_trackInfo = item.Tag as TrackInfo;

				string sPath = m_trackInfo.File;
				if (m_trackInfo.Hash.Length == 0)
				{
					m_trackInfo = MediaUtil.GetTrackInfoForFile(sPath, false, true);
					FrmLibraryMaint.PublishErrors();

					m_trackInfo.RefreshedFromFile = true;
					MediaUtil.RefreshPlaylistListViewItem(m_trackInfo, item);
				}
				else
				{
					// Cache the hash
					string sHash = m_trackInfo.Hash;

					if (!m_trackInfo.RefreshedFromFile)
					{
						// We haven't yet refreshed the track info from the file, so do that now
						m_trackInfo = MediaUtil.GetTrackInfoForFile(sPath);
						FrmLibraryMaint.PublishErrors();

						m_trackInfo.RefreshedFromFile = true;
						MediaUtil.RefreshPlaylistListViewItem(m_trackInfo, item);
					}

					// Restore the hash since it was lost by regenerating the TrackInfo
					m_trackInfo.Hash = sHash;
				}
				m_lviCurrent.Font = new Font(m_lviCurrent.Font.FontFamily, m_lviCurrent.Font.Size, FontStyle.Bold);
				m_txtFileName.Text = sPath;
				m_gbxCurrentlyPlaying.Text = "Currently Playing Playlist Track " + m_lviCurrent.Text;

				m_media = new MediaInterface();
				m_media.SmoothPlayPause = MediaUtil.Settings.SmoothPlayPause;
				m_media.Error += new EventHandler<MediaErrorEventArgs>(m_media_Error);
				if (!m_media.Initialize(sPath, this, 1))
				{
					m_btnPlay.Enabled = false;
					m_btnPlay.BackgroundImage = global::MP3Player.Properties.Resources.play_gray;
					m_media = null;
					return false;
				}
				m_trkSeekBar.Maximum = m_media.Length;
				m_lblBitrate.Text = m_trackInfo.BitRate + " kbps";
				m_lblDuration.Text = MediaUtil.MSToTime(m_trkSeekBar.Maximum, false);

				string sTrackInfo = Path.GetFileName(m_txtFileName.Text);
				string sTrackInfoShade = sTrackInfo;
				if (!string.IsNullOrEmpty(m_trackInfo.Artist) && !string.IsNullOrEmpty(m_trackInfo.Title))
				{
					sTrackInfo = m_trackInfo.Title + " - " + m_trackInfo.Artist;
					sTrackInfoShade = m_trackInfo.Artist + " - " + m_trackInfo.Title;
				}

				if (m_trackInfo.Duration.HasValue)
				{
					sTrackInfoShade += " (" + MediaUtil.MSToTime(m_trackInfo.Duration.Value) + ")";
				}

				if (MediaUtil.Settings.ShowPlaylistIndexInCompactMode)
				{
					sTrackInfoShade = m_lviCurrent.Text + ". " + sTrackInfoShade;
				}

				m_frmMain.Text = sTrackInfo + " - MP3 Player";
				m_frmMain.WindowShade.TrackInfo = sTrackInfoShade;
				m_frmMain.TrayIcon.Text = this.Text.Length > 63 ? this.Text.Substring(0, 63) : this.Text;
				m_media.SetVolume(m_trkVolume.Value);
				m_media.SetBalance(m_trkBalance.Value);

				m_btnShowFolder.Enabled = true;
				m_imgCurrent = MediaUtil.GetImageForFile(sPath);

				if (bAutoStart)
				{
					m_btnPlay_Click(null, null);
				}
				else
				{
					m_btnPlay.Enabled = true;
					m_btnPlay.BackgroundImage = global::MP3Player.Properties.Resources.play_bw;
					m_btnStop.Enabled = true;
					m_btnStop.BackgroundImage = global::MP3Player.Properties.Resources.stop_bw;
				}

				if (m_imgCurrent != null)
				{
					//NativeTextRenderer ntr = new NativeTextRenderer(Graphics.FromImage(m_imgCurrent));
					//ntr.DrawTransparentText(sTrackInfo, new Font(m_lviCurrent.Font.FontFamily, m_lviCurrent.Font.Size, FontStyle.Bold), Color.Blue, new Point(10, 10), new Size(200, 10));
					// TODO: This doesn't seem to work either
					m_frmMain.AlbumArt.Image = MediaUtil.ShrinkToFit(m_imgCurrent, m_frmMain.AlbumArt.Width, m_frmMain.AlbumArt.Height);
					//Bitmap bmp = m_imgCurrent as Bitmap;
					//IntPtr hBitmap = ntr.GetDib(bmp.Size);
					//IntPtr hBitmap = Glass.GetDib(bmp);
					//IntPtr hBitmap = bmp.GetHbitmap();
					//EnableCustomWindowPreview(this.Handle, true);
					//int rc = DwmSetIconicThumbnail(this.Handle, hBitmap, (uint)1);
					//if (rc != 0)
					//{
					//	throw Marshal.GetExceptionForHR(rc);
					//}
				}
				else
				{
					//EnableCustomWindowPreview(base.Handle, false);
					m_frmMain.AlbumArt.Image = null;
				}
				// This doesn't update when the window isn't visible so I need to find a better way of doing this
				//Point ptAlbumArtUL;
				//Point ptAlbumArtLR;
				//if (m_imgCurrent != null)
				//{
				//    ptAlbumArtUL = m_pbAlbumArt.FindForm().PointToClient(m_pbAlbumArt.Parent.PointToScreen(m_pbAlbumArt.Location));
				//    ptAlbumArtLR = new Point(ptAlbumArtUL.X + m_pbAlbumArt.Width, ptAlbumArtUL.Y + m_pbAlbumArt.Height);
				//    m_pbAlbumArt.Image = MediaUtil.ShrinkToFit(m_imgCurrent, m_pbAlbumArt.Width, m_pbAlbumArt.Height);
				//}
				//else
				//{
				//    ptAlbumArtUL = new Point(0, 0);
				//    ptAlbumArtLR = new Point(this.ClientSize.Width, this.ClientSize.Height);
				//    m_pbAlbumArt.Image = null;
				//}
				//RECT location = new RECT(ptAlbumArtUL.X, ptAlbumArtUL.Y, ptAlbumArtLR.X, ptAlbumArtLR.Y);
				//CLSID_TaskbarList.SetThumbnailClip(base.Handle, ref location);

				m_frmMain.MakePlaylistItemVisible(m_lviCurrent);

				OnOpened(new EventArgs());
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}

			return true;
		}

		/// <summary>
		/// Shows a popup notification in the corner of the screen with track information.
		/// </summary>
		public void ShowToastNotification()
		{
			FrmToastNotification frm = new FrmToastNotification();

			// Resize the notification based on configuration
			int nSizeDifference = MediaUtil.Settings.ToastSize - frm.Width;
			frm.Width += nSizeDifference;
			frm.Height += nSizeDifference;

			// Show the information on the notification
			frm.ShowAlbumArt(m_imgCurrent);
			frm.ShowTrackInfo(m_trackInfo);
			frm.StartPosition = FormStartPosition.Manual;

			// Determine which screen to put it in based on configuration
			Screen screen;
			if (MediaUtil.Settings.ToastScreen == PlayerSettings.Screens.Any)
			{
				// Find the screen that more-or-less matches the corner requested
				screen = Screen.PrimaryScreen;
				foreach (Screen screenCheck in Screen.AllScreens)
				{
					if ((MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.UpperLeft ||
						MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.LowerLeft) &&
						screenCheck.Bounds.Left < screen.Bounds.Left)
					{
						// Found (and need) a screen more to the left
						screen = screenCheck;
					}
					else if ((MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.UpperRight ||
						MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.LowerRight) &&
						screenCheck.Bounds.Right > screen.Bounds.Right)
					{
						// Found (and need) a screen more to the right
						screen = screenCheck;
					}
					else if ((MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.UpperRight ||
						MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.UpperLeft) &&
						screenCheck.Bounds.Top + 400 < screen.Bounds.Top)
					{
						// Found (and need) a screen more to the top (by at least 400 pixels to avoid the common case of slightly different heights side-by-side)
						screen = screenCheck;
					}
					else if ((MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.LowerRight ||
						MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.LowerLeft) &&
						screenCheck.Bounds.Bottom - 400 > screen.Bounds.Bottom)
					{
						// Found (and need) a screen more to the bottom (by at least 400 pixels to avoid the common case of slightly different heights side-by-side)
						screen = screenCheck;
					}
				}
			}
			else if (MediaUtil.Settings.ToastScreen == PlayerSettings.Screens.Primary)
			{
				screen = Screen.PrimaryScreen;
			}
			else //if (MediaUtil.Settings.ToastScreen == PlayerSettings.Screens.Current)
			{
				screen = Screen.FromControl(this);
			}

			// Determine which corner to put it in based on configuration
			int nInset = 2;
			int nRightmost = screen.WorkingArea.Width - frm.Width;
			int nBottommost = screen.WorkingArea.Height - frm.Height;
			if (MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.UpperLeft)
			{
				frm.Location = new Point(nInset, nInset);
			}
			else if (MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.UpperRight)
			{
				frm.Location = new Point(nRightmost - nInset, nInset);
			}
			else if (MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.LowerLeft)
			{
				frm.Location = new Point(nInset, nBottommost - nInset);
			}
			else //if (MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.LowerRight)
			{
				frm.Location = new Point(nRightmost - nInset, nBottommost - nInset);
			}

			bool bMainFormIsActive = WindowsShell.ApplicationIsActivated();
			Form frmActive = Form.ActiveForm;
			frm.Show();
			frm.TopMost = true;

			if (bMainFormIsActive)
			{
				frmActive.Activate();
			}
		}

		/// <summary>
		/// Starts playback.
		/// </summary>
		public void Play()
		{
			if (m_media == null)
			{
				OpenMedia(m_lviCurrent, false);
			}

			m_media.Muted = m_chkMute.Checked;
			m_media.Play();
			m_tmrPlaying.Start();
			m_btnPlay.Enabled = false;
			m_btnPlay.BackgroundImage = global::MP3Player.Properties.Resources.play_gray;
			m_btnPause.Enabled = true;
			m_btnPause.BackgroundImage = global::MP3Player.Properties.Resources.pause_bw;
			m_btnStop.Enabled = true;
			m_btnStop.BackgroundImage = global::MP3Player.Properties.Resources.stop_bw;

			if (MediaUtil.Settings.ShowToastNotifications)
			{
				ShowToastNotification();
			}

			OnPlaying(new EventArgs());
		}

		/// <summary>
		/// Pauses playback.
		/// </summary>
		public void Pause()
		{
			if (m_media == null)
			{
				return;
			}

			m_media.Pause();
			m_btnPlay.Enabled = true;
			m_btnPlay.BackgroundImage = global::MP3Player.Properties.Resources.play_bw;
			m_btnPause.Enabled = false;
			m_btnPause.BackgroundImage = global::MP3Player.Properties.Resources.pause_gray;
			m_btnStop.Enabled = true;
			m_btnStop.BackgroundImage = global::MP3Player.Properties.Resources.stop_bw;

			OnPaused(new EventArgs());
		}

		/// <summary>
		/// Stops playback.
		/// </summary>
		public void Stop()
		{
			if (m_media == null)
			{
				return;
			}

			m_media.Stop();
			m_tmrPlaying_Tick(null, null);
			m_tmrPlaying.Stop();
			m_trkSeekBar.Value = 0;
			m_btnPlay.Enabled = true;
			m_btnPlay.BackgroundImage = global::MP3Player.Properties.Resources.play_bw;
			m_btnPause.Enabled = false;
			m_btnPause.BackgroundImage = global::MP3Player.Properties.Resources.pause_gray;
			m_btnStop.Enabled = false;
			m_btnStop.BackgroundImage = global::MP3Player.Properties.Resources.stop_gray;
			this.Text = "MP3 Player";

			m_media.Dispose();
			m_media = null;

			OnStopped(new EventArgs());
		}

		/// <summary>
		/// Jumps to the previous track in the playlist.
		/// </summary>
		public void Previous()
		{
			if (m_frmMain.HasPreviousSong)
			{
				// Play previous track
				OpenMedia(m_frmMain.PreviousSong);
			}
		}

		/// <summary>
		/// Jumps to the next track in the playlist.
		/// </summary>
		public void Next()
		{
			if (m_frmMain.HasNextSong)
			{
				// Play next track
				OpenMedia(m_frmMain.NextSong);
			}
		}

		/// <summary>
		/// Gets or sets whether the audio is muted.
		/// </summary>
		public bool Muted
		{
			get { return m_chkMute.Checked; }
			set { m_chkMute.Checked = value; }
		}

		/// <summary>
		/// Gets or sets the volume.
		/// </summary>
		public int Volume
		{
			get { return m_trkVolume.Value; }
			set { m_trkVolume.Value = value; }
		}

		/// <summary>
		/// Gets or sets the balance.
		/// </summary>
		public int Balance
		{
			get { return m_trkBalance.Value; }
			set { m_trkBalance.Value = value; }
		}

		/// <summary>
		/// Refreshes the state of the Next Track and Previous Track buttons, so
		/// they aren't enabled if they wouldn't do anything.
		/// </summary>
		private void RefreshNextPreviousButtons()
		{
			if (m_frmMain.HasPreviousSong)
			{
				m_btnPrevious.Enabled = true;
				m_btnPrevious.BackgroundImage = global::MP3Player.Properties.Resources.previous_bw;
			}
			else
			{
				m_btnPrevious.Enabled = false;
				m_btnPrevious.BackgroundImage = global::MP3Player.Properties.Resources.previous_gray;
			}
			if (m_frmMain.HasNextSong)
			{
				m_btnNext.Enabled = true;
				m_btnNext.BackgroundImage = global::MP3Player.Properties.Resources.next_bw;
			}
			else
			{
				m_btnNext.Enabled = false;
				m_btnNext.BackgroundImage = global::MP3Player.Properties.Resources.next_gray;
			}
		}

		/// <summary>
		/// Updates all displays showing the amount of time that has played, given the milliseconds played.
		/// </summary>
		/// <param name="nPos"></param>
		internal void DisplayTrackTime(int nPos)
		{
			m_trkSeekBar.Value = nPos > m_trkSeekBar.Maximum ? m_trkSeekBar.Maximum : nPos;
			m_lblTime.Text = MediaUtil.MSToTime(m_trkSeekBar.Value, false) + " / (" + MediaUtil.MSToTime(m_trkSeekBar.Maximum - m_trkSeekBar.Value, false) + ")";
			m_frmMain.WindowShade.TrackTime = m_trkSeekBar.Value;
		}

		/// <summary>
		/// Plays the next item in the playlist after the one played most recently.
		/// If there are no more, does nothing.
		/// </summary>
		private void PlayNext()
		{
			if (m_btnNext.Enabled)
			{
				m_btnNext_Click(null, null);
				m_btnPlay_Click(null, null);
			}
		}

		protected override void WndProc(ref Message m)
		{
			if (m.Msg == MediaInterface.MM_MCINOTIFY)
			{
				// This is triggered when the file starts playing
				if (m.WParam.ToInt32() == 1)
				{
					// This is triggered when the file stops playing
					m_btnStop_Click(null, null);
					OnFinishedTrack(new EventArgs());
				}
			}

			base.WndProc(ref m);
		}

		#region Properties

		public bool CanPlay
		{
			get { return m_btnPlay.Enabled; }
		}

		public bool CanPause
		{
			get { return m_btnPause.Enabled; }
		}

		public bool CanStop
		{
			get { return m_btnStop.Enabled; }
		}

		public bool CanPreviousTrack
		{
			get { return m_btnPrevious.Enabled; }
		}

		public bool CanNextTrack
		{
			get { return m_btnNext.Enabled; }
		}

		public Image Image
		{
			get { return m_imgCurrent; }
		}

		public double CurrentPosition
		{
			get
			{
				return (double)m_trkSeekBar.Value / (double)(m_trkSeekBar.Maximum - m_trkSeekBar.Minimum);
			}
			set
			{
				if (m_media == null)
				{
					return;
				}

				m_trkSeekBar.Value = m_trkSeekBar.Minimum + (int)(value * (m_trkSeekBar.Maximum - m_trkSeekBar.Minimum));
				m_media.Seek(m_trkSeekBar.Value);
			}
		}

		#endregion Properties

		#region Event Triggers

		protected virtual void OnOpened(EventArgs e)
		{
			if (Opened != null)
			{
				Opened(this, e);
			}
		}

		protected virtual void OnPlaying(EventArgs e)
		{
			if (Playing != null)
			{
				Playing(this, e);
			}
		}

		protected virtual void OnPaused(EventArgs e)
		{
			if (Paused != null)
			{
				Paused(this, e);
			}
		}

		protected virtual void OnStopped(EventArgs e)
		{
			if (Stopped != null)
			{
				Stopped(this, e);
			}
		}

		protected virtual void OnTrackTimeChanged(EventArgs e)
		{
			if (TrackTimeChanged != null)
			{
				TrackTimeChanged(this, e);
			}
		}

		protected virtual void OnFinishedTrack(EventArgs e)
		{
			if (FinishedTrack != null)
			{
				FinishedTrack(this, e);
			}
		}

		#endregion Event Triggers

		#region Trackbar Event Handlers

		/// <summary>
		/// Handles clicking directly in the seek bar to allow the user to jump directly to a location.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_trkSeekBar_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left && e.Y < 20)
			{
				// Trackbar is inset 14 pixels from the edges of the control on each side, so adjust accordingly
				double dFraction = (double)(e.X - 14) / (m_trkSeekBar.Width - 28);
				if (dFraction < 0)
				{
					dFraction = 0;
				}
				else if (dFraction > 1)
				{
					dFraction = 1;
				}

				m_trkSeekBar.Value = m_trkSeekBar.Minimum + Convert.ToInt32(dFraction * (m_trkSeekBar.Maximum - m_trkSeekBar.Minimum));

				if (m_media != null)
				{
					m_media.Seek(m_trkSeekBar.Value);
				}
			}
		}

		/// <summary>
		/// Jumps to the point in the track according to the seek bar.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_trkSeekBar_Scroll(object sender, EventArgs e)
		{
			if (m_media != null)
			{
				m_media.Seek(m_trkSeekBar.Value);
			}
		}

		/// <summary>
		/// Show a tooltip with the timestamp of the hovered position when the mouse hovers over the seek bar.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_trkSeekBar_MouseMove(object sender, MouseEventArgs e)
		{
			if (e.Y > 24)
			{
				// Ignore when the mouse isn't over the main part of the seekbar
				m_ttTrackTime.Active = false;
				return;
			}

			// Trackbar is inset 14 pixels from the edges of the control on each side, so adjust accordingly
			double dFraction = (double)(e.X - 14) / (m_trkSeekBar.Width - 28);
			if (dFraction < 0)
			{
				dFraction = 0;
			}
			else if (dFraction > 1)
			{
				dFraction = 1;
			}

			int nValue = m_trkSeekBar.Minimum + Convert.ToInt32(dFraction * (m_trkSeekBar.Maximum - m_trkSeekBar.Minimum));

			if (m_nLastToolTipValue - nValue > 1000 || m_nLastToolTipValue - nValue < -1000)
			{
				// Only reshow the tooltip if the mouse has moved more than 1 second
				m_nLastToolTipValue = nValue;
				m_ttTrackTime.Active = true;
				m_ttTrackTime.SetToolTip(m_trkSeekBar, MediaUtil.MSToTime(nValue, false));
			}
		}

		/// <summary>
		/// Updates the Windows 7 taskbar with a meter showing the seek bar location.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_trkSeekBar_ValueChanged(object sender, EventArgs e)
		{
			OnTrackTimeChanged(new EventArgs());
			m_frmMain.SetTaskbarProgress((sender as TrackBar).Value, (sender as TrackBar).Maximum);
		}

		/// <summary>
		/// Adjusts the volume when the user changes the value of the volume trackbar.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_trkVolume_Scroll(object sender, EventArgs e)
		{
			if (m_media != null)
			{
				m_media.SetVolume(m_trkVolume.Value);
			}
		}

		/// <summary>
		/// Ensures that if the volume trackbar value is programmatically changed, it still adjusts the volume.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_trkVolume_ValueChanged(object sender, EventArgs e)
		{
			if (m_media != null)
			{
				m_media.SetVolume(m_trkVolume.Value);
			}
		}

		private void m_trkVolume_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				// Trackbar is inset 14 pixels from the edges of the control on each side, so adjust accordingly
				double dFraction = (double)(e.X - 14) / (m_trkVolume.Width - 28);
				if (dFraction < 0)
				{
					dFraction = 0;
				}
				else if (dFraction > 1)
				{
					dFraction = 1;
				}

				m_trkVolume.Value = m_trkVolume.Minimum + Convert.ToInt32(dFraction * (m_trkVolume.Maximum - m_trkVolume.Minimum));

				if (m_media != null)
				{
					m_media.SetVolume(m_trkVolume.Value);
				}
			}
		}

		/// <summary>
		/// Adjusts the balance when the user changes the value of the balance trackbar.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_trkBalance_Scroll(object sender, EventArgs e)
		{
			if (m_media != null)
			{
				m_media.SetBalance(m_trkBalance.Value);
			}
		}

		private void m_trkBalance_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				// Trackbar is inset 14 pixels from the edges of the control on each side, so adjust accordingly
				double dFraction = (double)(e.X - 14) / (m_trkBalance.Width - 28);
				if (dFraction < 0)
				{
					dFraction = 0;
				}
				else if (dFraction > 1)
				{
					dFraction = 1;
				}

				m_trkBalance.Value = m_trkBalance.Minimum + Convert.ToInt32(dFraction * (m_trkBalance.Maximum - m_trkBalance.Minimum));

				if (m_media != null)
				{
					m_media.SetBalance(m_trkBalance.Value);
				}
			}
		}

		#endregion Trackbar Event Handlers

		#region Play Control Button Handlers

		/// <summary>
		/// Starts playback.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnPlay_Click(object sender, EventArgs e)
		{
			Play();
		}

		/// <summary>
		/// Pauses playback.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnPause_Click(object sender, EventArgs e)
		{
			Pause();
		}

		/// <summary>
		/// Stops playback.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnStop_Click(object sender, EventArgs e)
		{
			Stop();
		}

		/// <summary>
		/// Jumps to the previous track in the playlist.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnPrevious_Click(object sender, EventArgs e)
		{
			Previous();
		}

		/// <summary>
		/// Jumps to the next track in the playlist.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnNext_Click(object sender, EventArgs e)
		{
			Next();
		}

		#endregion Play Control Button Handlers

		/// <summary>
		/// Mutes or unmutes the volume depending the state of the mute check button.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_chkMute_CheckedChanged(object sender, EventArgs e)
		{
			if (m_media != null)
			{
				m_media.Muted = m_chkMute.Checked;
			}
		}

		/// <summary>
		/// Shows the folder containing the currently-playing file, highlighting it in Windows Explorer.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnShowFolder_Click(object sender, EventArgs e)
		{
			if (m_lviCurrent != null)
			{
				TrackInfo t = m_lviCurrent.Tag as TrackInfo;

				try
				{
					System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo("explorer.exe", "/select,\"" + t.File + "\"");
					System.Diagnostics.Process.Start(psi);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}

		/// <summary>
		/// Main timer that runs while playing a track, keeping the seekbar updated, and recording when a song has been played.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_tmrPlaying_Tick(object sender, EventArgs e)
		{
			if (m_media != null)
			{
				int nPos = m_media.GetCurrentPosition();
				DisplayTrackTime(nPos);

				// Track play count if it's played at least the specified percentage (default is 20%) of the track
				if (MediaUtil.Settings.TrackPlayCounts && !m_media.HasPlayedEnough && m_trkSeekBar.Maximum != 0 && (100 * m_trkSeekBar.Value / m_trkSeekBar.Maximum) > MediaUtil.Settings.TrackPlayCountsPercent)
				{
					m_media.HasPlayedEnough = true;
					MediaLibrary.CountPlay(m_trackInfo);
				}
			}
			else
			{
				m_trkSeekBar.Value = 0;
				m_lblTime.Text = "0:00 / (0:00)";
			}
		}

		/// <summary>
		/// Displays an error to the user when the media player has a problem.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_media_Error(object sender, MediaErrorEventArgs e)
		{
			if (m_bInError)
			{
				return;
			}

			m_bInError = true;
			m_btnStop_Click(null, null);
			m_frmMain.Text = "MP3 Player";

			MessageBox.Show("Error " + e.Error + ": " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			m_bInError = false;
		}

		/// <summary>
		/// Ensures the next/previous buttons are appropriately enabled or disabled when the playlist changes,
		/// and make sure the playlist index is correct.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void MainForm_PlaylistChanged(object sender, EventArgs e)
		{
			RefreshNextPreviousButtons();

			if (m_lviCurrent != null)
			{
				m_gbxCurrentlyPlaying.Text = "Currently Playing Playlist Track " + m_lviCurrent.Text;
			}
		}

		/// <summary>
		/// Play or enqueue any files dropped on this control.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void PnlPlayer_DragDrop(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				string[] asFileDropped = (string[])e.Data.GetData(DataFormats.FileDrop);
				m_frmMain.PerformDefaultFileOption(asFileDropped);
			}
		}

		/// <summary>
		/// Allow files to be dropped on this control.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void PnlPlayer_DragEnter(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				e.Effect = DragDropEffects.Copy;
			}
		}

	}
}
