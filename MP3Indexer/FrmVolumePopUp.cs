using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MP3Player
{
	public partial class FrmVolumePopUp : Form
	{
		private PnlPlayer m_player;

		public FrmVolumePopUp(PnlPlayer player)
		{
			InitializeComponent();

			m_player = player;
			m_trkVolume.Value = m_player.Volume;
			m_chkMute.Checked = m_player.Muted;

			this.Icon = FrmMain.ApplicationIcon;
		}

		private void FrmVolumePopUp_Deactivate(object sender, EventArgs e)
		{
			this.Close();
		}

		private void m_trkVolume_Scroll(object sender, EventArgs e)
		{
			if (m_player.Media != null)
			{
				m_player.Volume = m_trkVolume.Value;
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
				if (dFraction > 1)
				{
					dFraction = 1;
				}

				m_trkVolume.Value = m_trkVolume.Minimum + Convert.ToInt32(dFraction * (m_trkVolume.Maximum - m_trkVolume.Minimum));

				m_player.Volume = m_trkVolume.Value;
			}
		}

		private void m_chkMute_CheckedChanged(object sender, EventArgs e)
		{
			m_player.Muted = m_chkMute.Checked;
		}
	}
}