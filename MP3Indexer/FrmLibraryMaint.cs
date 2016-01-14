using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace MP3Player
{
	public partial class FrmLibraryMaint : Form, IProgressMonitor
	{
		private string m_sLastWhereClause;
		private int m_nGroupNo = 1;
		private int m_nGroups = 1;
		private Timer m_timer = new Timer();
		private string[] m_asFilesToLoad;

		private const string DefaultStatus = "Drag and drop files here to add them to the library";
		public static string ProgressStatus = FrmLibraryMaint.DefaultStatus;
		public static int ProgressMaximum = 0;
		public static int ProgressCurrent = 0;

		public FrmLibraryMaint(string sLastWhereClause)
		{
			InitializeComponent();

			this.Icon = FrmMain.ApplicationIcon;

			m_sLastWhereClause = sLastWhereClause;

			List<string> asPaths = MediaLibrary.GetPaths();
			foreach (string sPath in asPaths)
			{
				m_lbxPaths.Items.Add(sPath);
			}

			// Refresh progress meter and job status every 500 ms
			m_timer.Interval = 500;
			m_timer.Tick += new EventHandler(m_timer_Tick);
			m_timer.Start();
		}

		/// <summary>
		/// Refreshes the progress bar and the status label with the current job's progress.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_timer_Tick(object sender, EventArgs e)
		{
			if (!m_pbProgress.IsDisposed && !m_lblDragAndDrop.IsDisposed)
			{
				m_pbProgress.Maximum = FrmLibraryMaint.ProgressMaximum;
				m_pbProgress.Value = FrmLibraryMaint.ProgressCurrent;
				m_lblDragAndDrop.Text = FrmLibraryMaint.ProgressStatus;
				if (FrmLibraryMaint.ProgressStatus == FrmLibraryMaint.DefaultStatus)
				{
					m_lblDragAndDrop.TextAlign = ContentAlignment.MiddleCenter;
				}
				else
				{
					m_lblDragAndDrop.TextAlign = ContentAlignment.MiddleLeft;
				}

				// Enables or disables all the buttons that affect the library.
				bool bEnable = FrmLibraryMaint.ProgressMaximum == FrmLibraryMaint.ProgressCurrent;
				Button[] btns = new Button[] { m_btnAddToLibrary, m_btnDeleteAll, m_btnDeleteResults, m_btnRefreshHighlighted, m_btnRefreshLibrary,
					m_btnRefreshTags, m_btnReloadHighlighted, m_btnReloadLibrary, m_btnRemoveHighlighted };
				foreach (Button btn in btns)
				{
					if (!btn.IsDisposed)
					{
						btn.Enabled = bEnable;
					}
				}
			}
		}

		/// <summary>
		/// Outputs any media library related errors that have been accumulated.
		/// </summary>
		public static void PublishErrors()
		{
			if (MediaLibrary.Errors.Count > 0)
			{
				StringBuilder sb = new StringBuilder();
				foreach (string sError in MediaLibrary.Errors)
				{
					sb.AppendLine(sError);
				}
				MessageBox.Show(sb.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				MediaLibrary.Errors.Clear();
			}
		}

		/// <summary>
		/// Adds the path specified in the text box to the media library.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnAddToLibrary_Click(object sender, EventArgs e)
		{
			if (!Directory.Exists(m_txtPath.Text))
			{
				MessageBox.Show("The given path is not valid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			DialogResult result = MessageBox.Show("Are you sure you want to search this path for tracks?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result != DialogResult.Yes)
			{
				return;
			}

			this.UseWaitCursor = true;
			m_lbxPaths.Items.Add(m_txtPath.Text);

			MediaLibrary.AddPath(m_txtPath.Text);

			FrmMain.Worker.DoWork += new DoWorkEventHandler(AddToLibrary_DoWork);
			FrmMain.Worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(Worker_RunWorkerCompleted);
			FrmMain.Worker.RunWorkerAsync();
			this.UseWaitCursor = false;
		}

		/// <summary>
		/// Adds the path specified in the text box to the media library.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void AddToLibrary_DoWork(object sender, DoWorkEventArgs e)
		{
			m_nGroupNo = 1;
			m_nGroups = 1;
			MediaLibrary.AddPathToLibrary(this, m_txtPath.Text, false);
			FrmMain.Worker.DoWork -= new DoWorkEventHandler(AddToLibrary_DoWork);
			FrmLibraryMaint.PublishErrors();
		}

		/// <summary>
		/// Allow files to be dropped onto this window.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void FrmLibraryMaint_DragEnter(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				e.Effect = DragDropEffects.Copy;
			}
		}

		/// <summary>
		/// Handles dropping files onto this window.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void FrmLibraryMaint_DragDrop(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				this.UseWaitCursor = true;
				m_asFilesToLoad = (string[])e.Data.GetData(DataFormats.FileDrop);
				FrmMain.Worker.DoWork += new DoWorkEventHandler(DragDrop_DoWork);
				FrmMain.Worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(Worker_RunWorkerCompleted);
				FrmMain.Worker.RunWorkerAsync();
				this.UseWaitCursor = false;
			}
		}

		/// <summary>
		/// Handles dropping files onto this window.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void DragDrop_DoWork(object sender, DoWorkEventArgs e)
		{
			m_nGroups = m_asFilesToLoad.Length;
			m_nGroupNo = 1;
			foreach (string sFileDropped in m_asFilesToLoad)
			{
				if (Directory.Exists(sFileDropped))
				{
					MediaLibrary.AddPathToLibrary(this, sFileDropped, false);
				}
				else
				{
					MediaLibrary.AddFileToLibrary(sFileDropped, true, true);
				}

				m_nGroupNo++;
			}

			FrmMain.Worker.DoWork -= new DoWorkEventHandler(DragDrop_DoWork);
			FrmLibraryMaint.PublishErrors();
		}

		/// <summary>
		/// Deletes everything from the library.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnDeleteAll_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Are you sure you want to delete everything from the library?  This is irreversable.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result != DialogResult.Yes)
			{
				return;
			}

			MediaLibrary.DeleteLibrary();
		}

		/// <summary>
		/// Displays a folder browser so the user can pick the path to import from.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnPathPick_Click(object sender, EventArgs e)
		{
			FolderBrowserDialog dlg = new FolderBrowserDialog();
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				m_txtPath.Text = dlg.SelectedPath;
			}
		}

		/// <summary>
		/// Deletes all results displayed in the library search results window from the library.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnDeleteResults_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Are you sure you want to delete all queried results from the library?  This is irreversable.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result != DialogResult.Yes)
			{
				return;
			}

			try
			{
				MediaLibrary.DeleteLibrary(m_sLastWhereClause);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		/// <summary>
		/// Refreshes the tags and removes missing files from everything in the library.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnRefreshTags_Click(object sender, EventArgs e)
		{
			this.UseWaitCursor = true;
			MediaLibrary.RemoveMissing(true);
			this.UseWaitCursor = false;
		}

		/// <summary>
		/// Refreshes the entire media library, adding new files, removing those that are missing, and refreshing tags and audio data.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnReloadLibrary_Click(object sender, EventArgs e)
		{
			foreach (string sPath in m_lbxPaths.Items)
			{
				if (!Directory.Exists(sPath))
				{
					MessageBox.Show("Cannot refresh library.  The following path is not valid: " + sPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}

			DialogResult result = MessageBox.Show("Are you sure you want to completely reload all data for the library?  (Manually added files will be retained if they still exist.)", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result != DialogResult.Yes)
			{
				return;
			}

			this.UseWaitCursor = true;
			m_nGroupNo = 1;
			m_nGroups = m_lbxPaths.Items.Count;
			foreach (string sPath in m_lbxPaths.Items)
			{
				MediaLibrary.ReloadLibraryForPath(this, sPath);
				m_nGroupNo++;
			}

			MediaLibrary.RefreshTagsAndRemoveMissingAdditionalTracks();
			this.UseWaitCursor = false;
			FrmLibraryMaint.PublishErrors();
		}

		/// <summary>
		/// Refreshes the entire media library, adding new files, removing those that are missing, and refreshing tags (but not inspecting the audio data itself).
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnRefreshLibrary_Click(object sender, EventArgs e)
		{
			foreach (string sPath in m_lbxPaths.Items)
			{
				if (!Directory.Exists(sPath))
				{
					MessageBox.Show("Cannot refresh library.  The following path is not valid: " + sPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}

			DialogResult result = MessageBox.Show("Are you sure you want to refresh data for the library?  New files will be added, missing files will be removed, and existing files will have tags refreshed.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result != DialogResult.Yes)
			{
				return;
			}

			this.UseWaitCursor = true;
			FrmMain.Worker.DoWork += new DoWorkEventHandler(RefreshLibrary_DoWork);
			FrmMain.Worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(Worker_RunWorkerCompleted);
			FrmMain.Worker.RunWorkerAsync();
			this.UseWaitCursor = false;
		}

		/// <summary>
		/// Refreshes the entire media library, adding new files, removing those that are missing, and refreshing tags (but not inspecting the audio data itself).
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void RefreshLibrary_DoWork(object sender, DoWorkEventArgs e)
		{
			m_nGroupNo = 1;
			m_nGroups = m_lbxPaths.Items.Count;
			foreach (string sPath in m_lbxPaths.Items)
			{
				//OLD: MediaLibrary.RefreshLibraryForPath(this, sPath);
				MediaLibrary.RefreshLibraryForPathNew(this, sPath);
				m_nGroupNo++;
			}

			// TODO: This isn't showing the progress yet
			//OLD: MediaLibrary.RemoveMissing(false);
			MediaLibrary.RefreshTagsAndRemoveMissingAdditionalTracks();

			FrmMain.Worker.DoWork -= new DoWorkEventHandler(RefreshLibrary_DoWork);
			FrmLibraryMaint.PublishErrors();
		}

		/// <summary>
		/// Refreshes the media library for the higlighted paths, adding new files and removing those that are missing.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnReloadHighlighted_Click(object sender, EventArgs e)
		{
			foreach (string sPath in m_lbxPaths.SelectedItems)
			{
				if (!Directory.Exists(sPath))
				{
					MessageBox.Show("Cannot refresh library.  The following path is not valid: " + sPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}

			DialogResult result = MessageBox.Show("Are you sure you want to completely reload all data for the highlighted paths?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result != DialogResult.Yes)
			{
				return;
			}

			this.UseWaitCursor = true;
			m_nGroupNo = 1;
			m_nGroups = m_lbxPaths.SelectedItems.Count;
			foreach (string sPath in m_lbxPaths.SelectedItems)
			{
				MediaLibrary.ReloadLibraryForPath(this, sPath);
				m_nGroupNo++;
			}
			this.UseWaitCursor = false;
			FrmLibraryMaint.PublishErrors();
		}

		private void m_btnRefreshHighlighted_Click(object sender, EventArgs e)
		{
			foreach (string sPath in m_lbxPaths.SelectedItems)
			{
				if (!Directory.Exists(sPath))
				{
					MessageBox.Show("Cannot refresh library.  The following path is not valid: " + sPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}

			DialogResult result = MessageBox.Show("Are you sure you want to completely reload all data for the highlighted paths?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result != DialogResult.Yes)
			{
				return;
			}

			this.UseWaitCursor = true;
			m_nGroupNo = 1;
			m_nGroups = m_lbxPaths.SelectedItems.Count;
			foreach (string sPath in m_lbxPaths.SelectedItems)
			{
				MediaLibrary.RefreshLibraryForPath(this, sPath);
				MediaLibrary.RemoveMissing(false, sPath);
				m_nGroupNo++;
			}
			this.UseWaitCursor = false;
			FrmLibraryMaint.PublishErrors();
		}

		/// <summary>
		/// Deletes everything in the media library for the higlighted paths.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnRemoveHighlighted_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Are you sure you want to delete everything from the library for the highlighted paths?  This is irreversable.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result != DialogResult.Yes)
			{
				return;
			}

			List<string> asPathsToDelete = new List<string>();
			foreach (string sPath in m_lbxPaths.SelectedItems)
			{
				MediaLibrary.DeleteLibrary("where FILENAME like " + MediaLibrary.FormatSQL(sPath, true));
				MediaLibrary.RemovePath(sPath);
				asPathsToDelete.Add(sPath);
			}

			foreach (string sPath in asPathsToDelete)
			{
				m_lbxPaths.Items.Remove(sPath);
			}
		}

		/// <summary>
		/// Resets the play counts for all tracks.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnResetPlayCounts_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Are you sure you want to reset play counts for all files, including those not in your library?  This is irreversable.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result != DialogResult.Yes)
			{
				return;
			}

			MediaLibrary.DeletePlayCounts();
		}

		/// <summary>
		/// Launches the hidden SQL editor when double-clicked.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lblDragAndDrop_Click(object sender, EventArgs e)
		{
			FrmLibrarySQL frm = new FrmLibrarySQL();
			frm.ShowDialog();
		}

		/// <summary>
		/// Restores the status text when a library job finishes running.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			FrmLibraryMaint.ProgressCurrent = 1;
			FrmLibraryMaint.ProgressMaximum = 1;
			FrmLibraryMaint.ProgressStatus = FrmLibraryMaint.DefaultStatus;
		}

		/// <summary>
		/// Resets the progress meter if it has already finished when the user closes the screen.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void FrmLibraryMaint_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (FrmLibraryMaint.ProgressCurrent == FrmLibraryMaint.ProgressMaximum)
			{
				FrmLibraryMaint.ProgressCurrent = 0;
				FrmLibraryMaint.ProgressMaximum = 0;
			}
		}

		#region IProgressMonitor Members

		/// <summary>
		/// Stores the progress from the worker thread so the timer on the main thread can refresh the progress.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		public void ShowProgress(object sender, ProgressMonitorArgs e)
		{
			FrmLibraryMaint.ProgressMaximum = e.Total * m_nGroups;
			FrmLibraryMaint.ProgressCurrent = e.Current + ((m_nGroupNo - 1) * e.Total);
			FrmLibraryMaint.ProgressStatus = e.Status;
		}

		#endregion IProgressMonitor Members

	}
}