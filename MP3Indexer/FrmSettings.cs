using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MP3Player
{
	public partial class FrmSettings : Form
	{
		public FrmSettings()
		{
			InitializeComponent();

			this.Icon = FrmMain.ApplicationIcon;

			m_chkAlwaysOnTopCompact.Checked = MediaUtil.Settings.AlwaysOnTopCompact;
			m_chkRefreshLoadingPlaylist.Checked = MediaUtil.Settings.RefreshLoadingPlaylist;
			m_chkRefreshPlaylistAdd.Checked = MediaUtil.Settings.RefreshPlaylistAdd;
			m_chkShowInTaskbar.Checked = MediaUtil.Settings.ShowInTaskbar;
			m_chkShowInTray.Checked = MediaUtil.Settings.ShowInTray;
			m_chkRememberPlaylist.Checked = MediaUtil.Settings.RememberPlaylist;
			m_txtDefaultPlaylistFile.Text = MediaUtil.Settings.DefaultPlaylistFile;
			m_chkSmoothPlayPause.Checked = MediaUtil.Settings.SmoothPlayPause;
			m_chkTrackPlayCounts.Checked = MediaUtil.Settings.TrackPlayCounts;
			m_chkRetainTimestamp.Checked = MediaUtil.Settings.RetainTimestamp;
			m_chkIgnoreTheSort.Checked = MediaUtil.Settings.IgnoreTheSort;

			if (MediaUtil.Settings.DefaultLibraryAction == "replace")
			{
				m_rbReplace.Checked = true;
			}
			else if (MediaUtil.Settings.DefaultLibraryAction == "play")
			{
				m_rbPlay.Checked = true;
			}
			else //if (MediaUtil.Settings.DefaultLibraryAction == "enqueue")
			{
				m_rbEnqueue.Checked = true;
			}
		}

		private void m_btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void m_btnSave_Click(object sender, EventArgs e)
		{
			MediaUtil.Settings.AlwaysOnTopCompact = m_chkAlwaysOnTopCompact.Checked;
			MediaUtil.Settings.RefreshLoadingPlaylist = m_chkRefreshLoadingPlaylist.Checked;
			MediaUtil.Settings.RefreshPlaylistAdd = m_chkRefreshPlaylistAdd.Checked;
			MediaUtil.Settings.ShowInTaskbar = m_chkShowInTaskbar.Checked;
			MediaUtil.Settings.ShowInTray = m_chkShowInTray.Checked;
			MediaUtil.Settings.RememberPlaylist = m_chkRememberPlaylist.Checked;
			MediaUtil.Settings.DefaultPlaylistFile = m_txtDefaultPlaylistFile.Text;
			MediaUtil.Settings.SmoothPlayPause = m_chkSmoothPlayPause.Checked;
			MediaUtil.Settings.TrackPlayCounts = m_chkTrackPlayCounts.Checked;
			MediaUtil.Settings.RetainTimestamp = m_chkRetainTimestamp.Checked;
			MediaUtil.Settings.IgnoreTheSort = m_chkIgnoreTheSort.Checked;

			if (m_rbReplace.Checked)
			{
				MediaUtil.Settings.DefaultLibraryAction = "replace";
			}
			else if (m_rbPlay.Checked)
			{
				MediaUtil.Settings.DefaultLibraryAction = "play";
			}
			else //if (m_rbEnqueue.Checked)
			{
				MediaUtil.Settings.DefaultLibraryAction = "enqueue";
			}

			MediaUtil.Settings.SaveSettings();
			Close();
		}
	}
}