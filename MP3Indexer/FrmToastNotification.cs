using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MP3Player
{
	public partial class FrmToastNotification : Form
	{
		private Timer m_tmrTimer = new Timer();
		private Timer m_tmrFade = new Timer();
		private bool m_bFadeIn = true;

		public FrmToastNotification()
		{
			InitializeComponent();
			m_tmrTimer.Interval = 1000 * MediaUtil.Settings.ToastDuration;
			m_tmrTimer.Tick += new EventHandler(m_tmrTimer_Tick);
			m_tmrFade.Interval = 50;
			m_tmrFade.Tick += new EventHandler(m_tmrFade_Tick);
			this.Opacity = 0;
		}

		/// <summary>
		/// Shows the given album art in the picture box, hiding it if there is none.
		/// </summary>
		/// <param name="imgCurrent"></param>
		public void ShowAlbumArt(Image imgCurrent)
		{
			int nHeightLost = 0;
			if (imgCurrent != null)
			{
				m_pbAlbumArt.Image = MediaUtil.ShrinkToFit(imgCurrent, m_pbAlbumArt.Width, m_pbAlbumArt.Height);
				nHeightLost = m_pbAlbumArt.Height - m_pbAlbumArt.Image.Height;
			}
			else
			{
				nHeightLost = m_pbAlbumArt.Height;
			}
			this.Height -= nHeightLost;
		}

		/// <summary>
		/// Shows the given track information in the text labels.
		/// </summary>
		/// <param name="t"></param>
		public void ShowTrackInfo(TrackInfo t)
		{
			m_lblArtist.Text = t.Artist.Replace("&", "&&");
			m_lblAlbum.Text = t.Album.Replace("&", "&&");
			m_lblTitle.Text = t.Title.Replace("&", "&&");
			m_lblTime.Text = MediaUtil.MSToTime((int)t.Duration, false);
			m_lblYear.Text = t.Year.ToString();
			m_lblTrack.Text = t.Track;
		}

		/// <summary>
		/// Close this toast notification form when the timer ticks
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void FrmToastNotification_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		/// <summary>
		/// Start the timer going when this toast notification form is shown and stop it when it's not shown.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void FrmToastNotification_VisibleChanged(object sender, EventArgs e)
		{
			if (this.Visible)
			{
				m_tmrTimer.Start();
				m_tmrFade.Start();
			}
		}

		/// <summary>
		/// Fade out and close this window.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_tmrTimer_Tick(object sender, EventArgs e)
		{
			m_tmrFade.Start();
			m_tmrTimer.Stop();
		}

		/// <summary>
		/// Fade in or fade out this window
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_tmrFade_Tick(object sender, EventArgs e)
		{
			if (m_bFadeIn && this.Opacity >= 1.0)
			{
				m_tmrFade.Stop();
				m_bFadeIn = false;
				return;
			}
			else if (!m_bFadeIn && this.Opacity <= 0.0)
			{
				m_tmrFade.Stop();
				m_bFadeIn = true;
				this.Close();
				return;
			}

			// Take half a second to fade in (0.1 each time every 50 ms) and a full second to fade out (0.05 each time every 50 ms)
			double dStep = (m_bFadeIn ? 0.1 : -0.05);
			this.Opacity += dStep;
		}

	}
}