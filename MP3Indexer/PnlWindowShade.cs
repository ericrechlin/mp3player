using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace MP3Player
{
	public partial class PnlWindowShade : UserControl
	{
		private FrmMain m_frmMain;
		private FrmVolumePopUp m_frmVolumePopUp;
		private bool m_bSizing;
		private int m_nMouseClickXPos = 0;
		private const int WM_NCLBUTTONDOWN = 0xA1;
		private const int HT_CAPTION = 0x2;
		private Timer m_tmrTimer = new Timer();
		private bool m_bGoingLeft = false;
		private int m_nCounter = 0;
		private int m_nDesignHeight = 18;
		private bool m_bShowRemaining = false;
		private Point m_ptCursorPosition = Cursor.Position;

		[DllImportAttribute("user32.dll")]
		public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
		[DllImportAttribute("user32.dll")]
		public static extern bool ReleaseCapture();

		public PnlWindowShade(FrmMain frm)
		{
			InitializeComponent();
			m_pnlTrackInfo.ForeColor = Color.FromArgb(162, 193, 204);
			m_nDesignHeight = this.Height;

			m_frmMain = frm;
			m_tmrTimer.Interval = 50;
			m_tmrTimer.Tick += new EventHandler(m_tmrTimer_Tick);
			m_tmrTimer.Start();
		}

		/// <summary>
		/// Ensure the main form (the container of this) has the right height based on this control's height.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void PnlWindowShade_VisibleChanged(object sender, EventArgs e)
		{
			if (!this.Visible)
			{
				return;
			}

			m_pnlSeekBar.Visible = MediaUtil.Settings.SeekBarInCompactMode;
			m_splVariable.Visible = MediaUtil.Settings.SeekBarInCompactMode;
			m_pnlSeekBar.Width = MediaUtil.Settings.SeekBarWidthInCompactMode;
			m_frmMain.Height = this.Height;
		}

		/// <summary>
		/// Play or enqueue any files dropped on this window.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void PnlWindowShade_DragDrop(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				string[] asFileDropped = (string[])e.Data.GetData(DataFormats.FileDrop);
				m_frmMain.PerformDefaultFileOption(asFileDropped);
			}
		}

		/// <summary>
		/// Allow files to be dropped on this window.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void PnlWindowShade_DragEnter(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				e.Effect = DragDropEffects.Copy;
			}
		}

		/// <summary>
		/// Scroll the track info left and right if it is too wide to fit in the current size of the label.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_tmrTimer_Tick(object sender, EventArgs e)
		{
			// Check to see whether we need to scroll
			if (m_lblTrackInfo.Width > m_pnlTrackInfo.Width - m_lblTrackTime.Width)
			{
				// If the counter is over 0, we need to wait rather than scroll so we can pause at each end
				if (m_nCounter > 0)
				{
					m_nCounter--;
					return;
				}

				// If either of these conditions are met, we need to change direction
				if (m_bGoingLeft && m_lblTrackInfo.Right <= m_pnlTrackInfo.Width + 1)
				{
					// Pause for two seconds before we start going right
					m_nCounter = 2000 / m_tmrTimer.Interval;
					m_lblTrackInfo.Left = m_pnlTrackInfo.Width - m_lblTrackInfo.Width;
					m_bGoingLeft = false;
				}
				else if (!m_bGoingLeft && m_lblTrackInfo.Left >= m_lblTrackTime.Width - 1)
				{
					// Pause for two seconds before we start going left
					m_nCounter = 2000 / m_tmrTimer.Interval;
					m_lblTrackInfo.Left = m_lblTrackTime.Width;
					m_bGoingLeft = true;
				}

				m_lblTrackInfo.Left -= m_bGoingLeft ? 1 : -1;
			}
			else
			{
				m_lblTrackInfo.Left = m_pnlTrackInfo.Width - m_lblTrackInfo.Width;
			}
		}

		public string TrackInfo
		{
			set
			{
				m_lblTrackInfo.Text = value.Replace("&", "&&");

				m_lblTrackInfo.Left = m_pnlTrackInfo.Width - m_lblTrackInfo.Width;
			}
		}

		public int TrackTime
		{
			set
			{
				string sTime = m_bShowRemaining ? "-" + MediaUtil.MSToTime(m_frmMain.CurrentPlayer.TrackInfo.Duration.Value - value, false) : MediaUtil.MSToTime(value, false);
				m_lblTrackTime.Text = " " + sTime;
				int nSeekKnobPosition = (int)(m_frmMain.CurrentPlayer.CurrentPosition * (m_pnlSeekBar.Width - m_pnlSeekKnob.Width));
				m_pnlSeekKnob.Left = nSeekKnobPosition;
			}
		}

		/// <summary>
		/// Hack to make the splitter have a background image.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_splVariable_Paint(object sender, PaintEventArgs e)
		{
			e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
			e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
			e.Graphics.DrawImage(global::MP3Player.Properties.Resources.background, -1, 0, m_splVariable.Width + 1, m_splVariable.Height);
		}

		#region Resizing and Moving Event Handlers

		/// <summary>
		/// Allows the user to click anywhere to drag the window around.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void PnlWindowShade_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left && sender != m_lblTrackTime)
			{
				ReleaseCapture();
				SendMessage(m_frmMain.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);

				if (m_frmVolumePopUp != null && m_frmVolumePopUp.Visible)
				{
					m_frmVolumePopUp.Location = new Point(m_frmMain.Location.X + 1, m_frmMain.Location.Y + 18);
				}
			}
		}

		private void m_pnlResizer_MouseDown(object sender, MouseEventArgs e)
		{
			m_bSizing = e.Button == MouseButtons.Left;
			if (m_bSizing)
			{
				m_pnlResizer.Cursor = Cursors.SizeWE;
			}
			m_nMouseClickXPos = e.Location.X;
		}

		private void m_pnlResizer_MouseMove(object sender, MouseEventArgs e)
		{
			if (m_bSizing)
			{
				int nAdj = e.Location.X - m_nMouseClickXPos;
				if (this.MinimumSize.Width <= m_frmMain.Width + nAdj)
				{
					m_frmMain.Width += nAdj;
					MediaUtil.Settings.DefaultCompactSize = m_frmMain.Size;
				}
			}
		}

		private void m_pnlResizer_MouseUp(object sender, MouseEventArgs e)
		{
			if (m_bSizing)
			{
				m_pnlResizer.Cursor = Cursors.Default;
			}
			m_bSizing = false;
		}

		private void m_splVariable_SplitterMoved(object sender, SplitterEventArgs e)
		{
			MediaUtil.Settings.SeekBarWidthInCompactMode = m_pnlSeekBar.Width;
		}

		private void m_pnlSeekKnob_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				m_nMouseClickXPos = e.X;
			}
		}

		/// <summary>
		/// Seeks the audio when the seek knob is dragged.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_pnlSeekKnob_MouseMove(object sender, MouseEventArgs e)
		{
			if (m_ptCursorPosition == Cursor.Position)
			{
				// Don't keep seeking if the mouse isn't moving
				return;
			}

			m_ptCursorPosition = Cursor.Position;

			if (e.Button == MouseButtons.Left)
			{
				int nXPos = e.X + m_pnlSeekKnob.Left - m_nMouseClickXPos;
				if (nXPos < 0)
				{
					nXPos = 0;
				}
				else if (nXPos > m_pnlSeekBar.Width - m_pnlSeekKnob.Width)
				{
					nXPos = m_pnlSeekBar.Width - m_pnlSeekKnob.Width;
				}

				m_frmMain.CurrentPlayer.CurrentPosition = nXPos / (double)(m_pnlSeekBar.Width - m_pnlSeekKnob.Width);
				m_pnlSeekKnob.Left = nXPos;
			}
		}

		#endregion Resizing and Moving Event Handlers

		#region Button Hover Event Handlers

		private void m_pnlResizer_MouseEnter(object sender, EventArgs e)
		{
			m_pnlResizer.Cursor = Cursors.SizeWE;
		}

		private void m_pnlResizer_MouseLeave(object sender, EventArgs e)
		{
			m_pnlResizer.Cursor = Cursors.Default;
		}

		private void m_pnlMenu_MouseEnter(object sender, EventArgs e)
		{
			m_pnlMenu.BackgroundImage = global::MP3Player.Properties.Resources.left_hover;
		}

		private void m_pnlMenu_MouseLeave(object sender, EventArgs e)
		{
			m_pnlMenu.BackgroundImage = global::MP3Player.Properties.Resources.left;
		}

		private void m_pnlExit_MouseEnter(object sender, EventArgs e)
		{
			m_pnlExit.BackgroundImage = global::MP3Player.Properties.Resources.exit_hover;
		}

		private void m_pnlExit_MouseLeave(object sender, EventArgs e)
		{
			m_pnlExit.BackgroundImage = global::MP3Player.Properties.Resources.exit;
		}

		private void m_pnlRestore_MouseEnter(object sender, EventArgs e)
		{
			m_pnlRestore.BackgroundImage = global::MP3Player.Properties.Resources.restore_hover;
		}

		private void m_pnlRestore_MouseLeave(object sender, EventArgs e)
		{
			m_pnlRestore.BackgroundImage = global::MP3Player.Properties.Resources.restore;
		}

		private void m_pnlMaximize_MouseEnter(object sender, EventArgs e)
		{
			m_pnlMaximize.BackgroundImage = global::MP3Player.Properties.Resources.maximize_hover;
		}

		private void m_pnlMaximize_MouseLeave(object sender, EventArgs e)
		{
			m_pnlMaximize.BackgroundImage = global::MP3Player.Properties.Resources.maximize;
		}

		private void m_pnlMinimize_MouseEnter(object sender, EventArgs e)
		{
			m_pnlMinimize.BackgroundImage = global::MP3Player.Properties.Resources.minimize_hover;
		}

		private void m_pnlMinimize_MouseLeave(object sender, EventArgs e)
		{
			m_pnlMinimize.BackgroundImage = global::MP3Player.Properties.Resources.minimize;
		}

		private void m_pnlPrevious_MouseEnter(object sender, EventArgs e)
		{
			m_pnlPrevious.BackgroundImage = global::MP3Player.Properties.Resources.previous_hover;
		}

		private void m_pnlPrevious_MouseLeave(object sender, EventArgs e)
		{
			m_pnlPrevious.BackgroundImage = global::MP3Player.Properties.Resources.previous;
		}

		private void m_pnlPlay_MouseEnter(object sender, EventArgs e)
		{
			m_pnlPlay.BackgroundImage = global::MP3Player.Properties.Resources.play_hover;
		}

		private void m_pnlPlay_MouseLeave(object sender, EventArgs e)
		{
			m_pnlPlay.BackgroundImage = global::MP3Player.Properties.Resources.play;
		}

		private void m_pnlPause_MouseEnter(object sender, EventArgs e)
		{
			m_pnlPause.BackgroundImage = global::MP3Player.Properties.Resources.pause_hover;
		}

		private void m_pnlPause_MouseLeave(object sender, EventArgs e)
		{
			m_pnlPause.BackgroundImage = global::MP3Player.Properties.Resources.pause;
		}

		private void m_pnlStop_MouseEnter(object sender, EventArgs e)
		{
			m_pnlStop.BackgroundImage = global::MP3Player.Properties.Resources.stop_hover;
		}

		private void m_pnlStop_MouseLeave(object sender, EventArgs e)
		{
			m_pnlStop.BackgroundImage = global::MP3Player.Properties.Resources.stop;
		}

		private void m_pnlNext_MouseEnter(object sender, EventArgs e)
		{
			m_pnlNext.BackgroundImage = global::MP3Player.Properties.Resources.next_hover;
		}

		private void m_pnlNext_MouseLeave(object sender, EventArgs e)
		{
			m_pnlNext.BackgroundImage = global::MP3Player.Properties.Resources.next;
		}

		private void m_pnlVol_MouseEnter(object sender, EventArgs e)
		{
			m_pnlVol.BackgroundImage = global::MP3Player.Properties.Resources.vol_hover;
		}

		private void m_pnlVol_MouseLeave(object sender, EventArgs e)
		{
			if (m_frmVolumePopUp == null || !m_frmVolumePopUp.Visible)
			{
				m_pnlVol.BackgroundImage = global::MP3Player.Properties.Resources.vol;
			}
		}

		#endregion Button Hover Event Handlers

		#region Button Click Event Handlers

		private void m_pnlRestore_Click(object sender, EventArgs e)
		{
			if (m_frmVolumePopUp != null && m_frmVolumePopUp.Visible)
			{
				m_pnlVol.BackgroundImage = global::MP3Player.Properties.Resources.vol;
				m_frmVolumePopUp.Close();
			}

			m_frmMain.RestoreFullWindow();
			m_frmMain.ControlBox = true;
			m_frmMain.TransparencyKey = Color.Empty;
		}

		private void m_pnlExit_Click(object sender, EventArgs e)
		{
			MediaUtil.Settings.DefaultCompactSize = this.Size;
			MediaUtil.Settings.DefaultCompactLocation = m_frmMain.Location;
			m_frmMain.Close();
		}

		private void m_pnlMaximize_Click(object sender, EventArgs e)
		{
			m_frmMain.RestoreFullWindow();
			m_frmMain.TransparencyKey = Color.Empty;
			m_frmMain.WindowState = FormWindowState.Maximized;
		}

		private void m_pnlMinimize_Click(object sender, EventArgs e)
		{
			m_frmMain.WindowState = FormWindowState.Minimized;
		}

		private void m_pnlPrevious_Click(object sender, EventArgs e)
		{
			if (m_frmMain.CurrentPlayer.CanPreviousTrack)
			{
				m_frmMain.CurrentPlayer.Previous();
			}
		}

		private void m_pnlPlay_Click(object sender, EventArgs e)
		{
			if (m_frmMain.CurrentPlayer.CanPlay)
			{
				m_frmMain.CurrentPlayer.Play();
			}
		}

		private void m_pnlPause_Click(object sender, EventArgs e)
		{
			if (m_frmMain.CurrentPlayer.CanPause)
			{
				m_frmMain.CurrentPlayer.Pause();
			}
		}

		private void m_pnlStop_Click(object sender, EventArgs e)
		{
			if (m_frmMain.CurrentPlayer.CanStop)
			{
				m_frmMain.CurrentPlayer.Stop();
			}
		}

		private void m_pnlNext_Click(object sender, EventArgs e)
		{
			if (m_frmMain.CurrentPlayer.CanNextTrack)
			{
				m_frmMain.CurrentPlayer.Next();
			}
		}

		private void m_pnlMenu_Click(object sender, EventArgs e)
		{
			m_frmMain.m_btnMenu_Click(sender, e);
		}

		/// <summary>
		/// When the track time is left-clicked, swap between showing elapsed time and remaining time.
		/// When the track time is right-clicked, show the toast notification.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lblTrackTime_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				m_bShowRemaining = !m_bShowRemaining;
			}
			else
			{
				m_frmMain.CurrentPlayer.ShowToastNotification();
			}
		}

		/// <summary>
		/// Shows or hides a popup window with a volume control.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_pnlVol_Click(object sender, EventArgs e)
		{
			if (m_frmVolumePopUp != null && m_frmVolumePopUp.Visible)
			{
				m_pnlVol.BackgroundImage = global::MP3Player.Properties.Resources.vol;
				m_frmVolumePopUp.Close();
			}
			else
			{
				m_pnlVol.BackgroundImage = global::MP3Player.Properties.Resources.vol_hover;
				m_frmVolumePopUp = new FrmVolumePopUp(m_frmMain.CurrentPlayer);
				m_frmVolumePopUp.StartPosition = FormStartPosition.Manual;

				// If any of the popup would be below the edge of the screen, make it above instead of below
				bool bIsInsideBounds = false;
				Point ptLoc = new Point(m_frmMain.Location.X + 1, m_frmMain.Location.Y + this.Height + m_frmVolumePopUp.Height);
				foreach (Screen s in Screen.AllScreens)
				{
					bIsInsideBounds = s.Bounds.Contains(ptLoc);
					if (bIsInsideBounds)
					{
						break;
					}
				}

				if (bIsInsideBounds)
				{
					m_frmVolumePopUp.Location = new Point(m_frmMain.Location.X + 1, m_frmMain.Location.Y + this.Height);
				}
				else
				{
					// Make it above the windowshade instead
					m_frmVolumePopUp.Location = new Point(m_frmMain.Location.X + 1, m_frmMain.Location.Y - m_frmVolumePopUp.Height);
				}

				m_frmVolumePopUp.Show();
				m_frmVolumePopUp.TopMost = m_frmMain.TopMost;
			}
		}

		/// <summary>
		/// Seeks to the position clicked on the seekbar.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_pnlSeekBar_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				int nOffset = 0;
				if (sender == m_pnlSeekBarRight)
				{
					nOffset = m_pnlSeekBarRight.Location.X;
				}
				double dFractionPlayed = (nOffset + e.X) / (double)(m_pnlSeekBar.Width);
				int nSeekKnobPosition = (int)(dFractionPlayed * (m_pnlSeekBar.Width - m_pnlSeekKnob.Width));
				m_pnlSeekKnob.Left = nSeekKnobPosition;
				m_frmMain.CurrentPlayer.CurrentPosition = dFractionPlayed;
			}
		}

		#endregion Button Click Event Handlers

	}
}
