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
			m_chkSingleInstance.Checked = MediaUtil.Settings.SingleInstance;
			m_chkRefreshLoadingPlaylist.Checked = MediaUtil.Settings.RefreshLoadingPlaylist;
			m_chkRefreshPlaylistAdd.Checked = MediaUtil.Settings.RefreshPlaylistAdd;
			m_chkShowInTaskbar.Checked = MediaUtil.Settings.ShowInTaskbar;
			m_chkShowInTray.Checked = MediaUtil.Settings.ShowInTray;
			m_chkRememberPlaylist.Checked = MediaUtil.Settings.RememberPlaylist;
			m_txtDefaultPlaylistFile.Text = MediaUtil.Settings.DefaultPlaylistFile;
			m_chkSmoothPlayPause.Checked = MediaUtil.Settings.SmoothPlayPause;
			m_chkTrackPlayCounts.Checked = MediaUtil.Settings.TrackPlayCounts;
			m_txtTrackPlayCountsPercent.Text = MediaUtil.Settings.TrackPlayCountsPercent.ToString();
			m_chkRetainTimestamp.Checked = MediaUtil.Settings.RetainTimestamp;
			m_chkIgnoreTheSort.Checked = MediaUtil.Settings.IgnoreTheSort;
			m_chkShowPlaylistIndexInCompactMode.Checked = MediaUtil.Settings.ShowPlaylistIndexInCompactMode;
			m_chkShowToastNotifications.Checked = MediaUtil.Settings.ShowToastNotifications;
			m_txtToastDuration.Text = MediaUtil.Settings.ToastDuration.ToString();
			m_txtToastSize.Text = MediaUtil.Settings.ToastSize.ToString();

			if (MediaUtil.Settings.DefaultLibraryAction == PlayerSettings.Actions.Replace)
			{
				m_rbReplace.Checked = true;
			}
			else if (MediaUtil.Settings.DefaultLibraryAction == PlayerSettings.Actions.Play)
			{
				m_rbPlay.Checked = true;
			}
			else //if (MediaUtil.Settings.DefaultLibraryAction == PlayerSettings.Actions.Enqueue)
			{
				m_rbEnqueue.Checked = true;
			}

			if (MediaUtil.Settings.DefaultFileAction == PlayerSettings.Actions.Replace)
			{
				m_rbReplaceFile.Checked = true;
			}
			else if (MediaUtil.Settings.DefaultFileAction == PlayerSettings.Actions.Play)
			{
				m_rbPlayFile.Checked = true;
			}
			else //if (MediaUtil.Settings.DefaultFileAction == PlayerSettings.Actions.Enqueue)
			{
				m_rbEnqueueFile.Checked = true;
			}

			if (MediaUtil.Settings.ToastScreen == PlayerSettings.Screens.Any)
			{
				m_rbAny.Checked = true;
			}
			else if (MediaUtil.Settings.ToastScreen == PlayerSettings.Screens.Primary)
			{
				m_rbPrimary.Checked = true;
			}
			else //if (MediaUtil.Settings.ToastScreen == PlayerSettings.Screens.Current)
			{
				m_rbCurrent.Checked = true;
			}

			if (MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.UpperLeft)
			{
				m_rbUpperLeft.Checked = true;
			}
			else if (MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.UpperRight)
			{
				m_rbUpperRight.Checked = true;
			}
			else if (MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.LowerLeft)
			{
				m_rbLowerLeft.Checked = true;
			}
			else //if (MediaUtil.Settings.ToastLocation == PlayerSettings.Corners.LowerRight)
			{
				m_rbLowerRight.Checked = true;
			}
		}

		private void m_btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void m_btnSave_Click(object sender, EventArgs e)
		{
			MediaUtil.Settings.AlwaysOnTopCompact = m_chkAlwaysOnTopCompact.Checked;
			MediaUtil.Settings.SingleInstance = m_chkSingleInstance.Checked;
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
			MediaUtil.Settings.ShowPlaylistIndexInCompactMode = m_chkShowPlaylistIndexInCompactMode.Checked;
			MediaUtil.Settings.ShowToastNotifications = m_chkShowToastNotifications.Checked;

			int nValue;
			if (Int32.TryParse(m_txtToastDuration.Text, out nValue))
			{
				MediaUtil.Settings.ToastDuration = nValue;
			}
			if (Int32.TryParse(m_txtToastSize.Text, out nValue))
			{
				MediaUtil.Settings.ToastSize = nValue;
			}
			if (Int32.TryParse(m_txtTrackPlayCountsPercent.Text, out nValue))
			{
				MediaUtil.Settings.TrackPlayCountsPercent = nValue;
			}

			if (m_rbReplace.Checked)
			{
				MediaUtil.Settings.DefaultLibraryAction = PlayerSettings.Actions.Replace;
			}
			else if (m_rbPlay.Checked)
			{
				MediaUtil.Settings.DefaultLibraryAction = PlayerSettings.Actions.Play;
			}
			else //if (m_rbEnqueue.Checked)
			{
				MediaUtil.Settings.DefaultLibraryAction = PlayerSettings.Actions.Enqueue;
			}

			if (m_rbReplaceFile.Checked)
			{
				MediaUtil.Settings.DefaultFileAction = PlayerSettings.Actions.Replace;
			}
			else if (m_rbPlayFile.Checked)
			{
				MediaUtil.Settings.DefaultFileAction = PlayerSettings.Actions.Play;
			}
			else //if (m_rbEnqueueFile.Checked)
			{
				MediaUtil.Settings.DefaultFileAction = PlayerSettings.Actions.Enqueue;
			}

			if (m_rbAny.Checked)
			{
				MediaUtil.Settings.ToastScreen = PlayerSettings.Screens.Any;
			}
			else if (m_rbPrimary.Checked)
			{
				MediaUtil.Settings.ToastScreen = PlayerSettings.Screens.Primary;
			}
			else //if (m_rbCurrent.Checked)
			{
				MediaUtil.Settings.ToastScreen = PlayerSettings.Screens.Current;
			}

			if (m_rbUpperLeft.Checked)
			{
				MediaUtil.Settings.ToastLocation = PlayerSettings.Corners.UpperLeft;
			}
			else if (m_rbUpperRight.Checked)
			{
				MediaUtil.Settings.ToastLocation = PlayerSettings.Corners.UpperRight;
			}
			else if (m_rbLowerLeft.Checked)
			{
				MediaUtil.Settings.ToastLocation = PlayerSettings.Corners.LowerLeft;
			}
			else //if (m_rbLowerRight.Checked)
			{
				MediaUtil.Settings.ToastLocation = PlayerSettings.Corners.LowerRight;
			}

			MediaUtil.Settings.SaveSettings();
			Close();
		}

	}
}