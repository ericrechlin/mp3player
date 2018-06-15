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
	public partial class FrmLibraryMaint : Form, IProgressMonitor
	{
		private string m_sLastWhereClause;
		private int m_nGroupNo = 1;
		private int m_nGroups = 1;
		private Timer m_timer = new Timer();
		private string[] m_asFilesToLoad;
		private bool m_bDoingWork = false;
		private DateTime m_dtStartTime;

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
				if (FrmLibraryMaint.ProgressCurrent < 0)
				{
					m_pbProgress.Style = ProgressBarStyle.Marquee;
				}
				else
				{
					m_pbProgress.Style = ProgressBarStyle.Continuous;
					m_pbProgress.Value = FrmLibraryMaint.ProgressCurrent;
				}
				m_lblDragAndDrop.Text = FrmLibraryMaint.ProgressStatus;
				if (FrmLibraryMaint.ProgressStatus == FrmLibraryMaint.DefaultStatus)
				{
					m_lblDragAndDrop.TextAlign = ContentAlignment.TopCenter;
				}
				else
				{
					m_lblDragAndDrop.TextAlign = ContentAlignment.TopLeft;
				}

				// Enables or disables all the buttons that affect the library.
				bool bEnable = FrmLibraryMaint.ProgressMaximum == FrmLibraryMaint.ProgressCurrent && !m_bDoingWork;
				Control[] ctrls = new Control[] { m_btnAddToLibrary, m_btnDeleteAll, m_btnDeleteResults, m_btnRemovePaths, m_btnRefreshPaths, m_btnRefreshPaths,
					m_btnRefresh, m_rbnRefreshAudio, m_rbnRefreshTags, m_rbnRefreshTags, m_rbnRefreshPathAudio, m_rbnRefreshPathFiles, m_rbnRefreshPathTags, m_btnOptimize };
				foreach (Control ctrl in ctrls)
				{
					if (!ctrl.IsDisposed)
					{
						ctrl.Enabled = bEnable;
					}
				}
			}
		}

		#region Add to Library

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

			// Make sure that the requested path is not already being handled
			foreach (object oPath in m_lbxPaths.Items)
			{
				string sExistingPathBase = oPath.ToString();
				if (!sExistingPathBase.EndsWith(Path.DirectorySeparatorChar.ToString()))
				{
					// Add a path separator to not accidentally find a folder starting with this folder's name
					sExistingPathBase += Path.DirectorySeparatorChar;
				}

				if (m_txtPath.Text.StartsWith(sExistingPathBase))
				{
					MessageBox.Show("The given path is already in the database.  If you want to add files in a new subfolder, either refresh the database for this path or drag-and-drop the files into the field below.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}

			// If any children of this folder already exist, confirm that the user wants to replace them with this parent
			string sPathBase = m_txtPath.Text;
			if (!sPathBase.EndsWith(Path.DirectorySeparatorChar.ToString()))
			{
				// Add a path separator to not accidentally find a folder starting with this folder's name
				sPathBase += Path.DirectorySeparatorChar;
			}

			bool bConfirmed = false;
			for (int i = m_lbxPaths.Items.Count; i > 0; i--)
			{
				string sPath = m_lbxPaths.Items[i - 1].ToString();
				if (sPath.StartsWith(sPathBase))
				{
					if (!bConfirmed)
					{
						DialogResult result2 = MessageBox.Show("A subset of the given path is already in the database, which is not allowed.  Would you like to replace it with the given path?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
						if (result2 != DialogResult.Yes)
						{
							return;
						}
					}
					else
					{
						bConfirmed = true;
					}

					// Remove this from the listbox since the user decided not to keep it
					m_lbxPaths.Items.RemoveAt(i - 1);
				}
			}

			DialogResult result = MessageBox.Show("Are you sure you want to search this path for tracks?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result != DialogResult.Yes)
			{
				return;
			}

			this.UseWaitCursor = true;
			m_dtStartTime = DateTime.Now;
			m_bDoingWork = true;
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
			MediaLibrary.AddPathToLibrary(this, m_txtPath.Text, true);
			FrmMain.Worker.DoWork -= new DoWorkEventHandler(AddToLibrary_DoWork);
			FrmLibraryMaint.PublishErrors();
		}

		#endregion Add to Library

		#region Refresh Library Options

		/// <summary>
		/// Refreshes the media library with the specified parameters.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnRefresh_Click(object sender, EventArgs e)
		{
			foreach (string sPath in m_lbxPaths.Items)
			{
				if (!Directory.Exists(sPath))
				{
					MessageBox.Show("Cannot refresh library.  The following path is not valid: " + sPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}

			if (m_rbnRefreshAudio.Checked)
			{
				// Full refreshes everything to calculate new audio hashes.  This means deleting all data from the paths and regenerating it all.
				// Files added manually will be individually refreshed.
				DialogResult result = MessageBox.Show("Are you sure you want to completely refresh all data for the library?  All files will be fully inspected with audio hashes recalculated.  (Manually added files will be retained if they still exist.)", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (result != DialogResult.Yes)
				{
					return;
				}

				this.UseWaitCursor = true;
				m_bDoingWork = false;
				m_dtStartTime = DateTime.Now;
				FrmMain.Worker.DoWork += new DoWorkEventHandler(RefreshAudio_DoWork);
				FrmMain.Worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(Worker_RunWorkerCompleted);
				FrmMain.Worker.RunWorkerAsync();
				this.UseWaitCursor = false;
			}
			else if (m_rbnRefreshTags.Checked)
			{
				// Adds new files, removes missing files, and refreshes tags for existing files.  Does not recalculate the audio hashes.
				DialogResult result = MessageBox.Show("Are you sure you want to refresh data for the library?  New files will be added, missing files will be removed, and existing files will have tags refreshed.  (Manually added files will be retained if they still exist.)", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (result != DialogResult.Yes)
				{
					return;
				}

				this.UseWaitCursor = true;
				m_bDoingWork = false;
				m_dtStartTime = DateTime.Now;
				FrmMain.Worker.DoWork += new DoWorkEventHandler(RefreshTags_DoWork);
				FrmMain.Worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(Worker_RunWorkerCompleted);
				FrmMain.Worker.RunWorkerAsync();
				this.UseWaitCursor = false;
			}
			else // if (m_rbnRefreshFiles.Checked)
			{
				// Do not refresh audio hashes or tags.  Just add new files and remove deleted files.
				DialogResult result = MessageBox.Show("Are you sure you want to update the library?  New files will be added, and missing files will be removed, but no tags will be refreshed.  (Manually added files will be retained if they still exist.)", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (result != DialogResult.Yes)
				{
					return;
				}

				this.UseWaitCursor = true;
				m_bDoingWork = false;
				m_dtStartTime = DateTime.Now;
				FrmMain.Worker.DoWork += new DoWorkEventHandler(RefreshFiles_DoWork);
				FrmMain.Worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(Worker_RunWorkerCompleted);
				FrmMain.Worker.RunWorkerAsync();
				this.UseWaitCursor = false;
			}
		}

		/// <summary>
		/// Full refreshes everything to calculate new audio hashes.  This means deleting all data from the paths and regenerating it all.
		/// Files added manually will be individually refreshed.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void RefreshAudio_DoWork(object sender, DoWorkEventArgs e)
		{
			m_nGroupNo = 1;
			m_nGroups = m_lbxPaths.Items.Count;
			foreach (string sPath in m_lbxPaths.Items)
			{
				MediaLibrary.ReloadLibraryForPath(this, sPath);
				m_nGroupNo++;
			}

			MediaLibrary.RefreshTracksNotInPaths(this, true, true);

			FrmMain.Worker.DoWork -= new DoWorkEventHandler(RefreshAudio_DoWork);
			FrmLibraryMaint.PublishErrors();
		}

		/// <summary>
		/// Refreshes the entire media library, adding new files, removing those that are missing, and refreshing tags (but not inspecting the audio data itself).
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void RefreshTags_DoWork(object sender, DoWorkEventArgs e)
		{
			m_nGroupNo = 1;
			m_nGroups = m_lbxPaths.Items.Count;
			foreach (string sPath in m_lbxPaths.Items)
			{
				MediaLibrary.RefreshLibraryForPath(this, sPath, true);
				m_nGroupNo++;
			}

			MediaLibrary.RefreshTracksNotInPaths(this, true, true);

			FrmMain.Worker.DoWork -= new DoWorkEventHandler(RefreshTags_DoWork);
			FrmLibraryMaint.PublishErrors();
		}

		/// <summary>
		/// Does a fast refresh of the media library, adding new files, and removing those that are missing, but not updating existing files.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void RefreshFiles_DoWork(object sender, DoWorkEventArgs e)
		{
			m_nGroupNo = 1;
			m_nGroups = m_lbxPaths.Items.Count;
			foreach (string sPath in m_lbxPaths.Items)
			{
				MediaLibrary.RefreshLibraryForPath(this, sPath, false);
				m_nGroupNo++;
			}

			MediaLibrary.RefreshTracksNotInPaths(this, false, false);

			FrmMain.Worker.DoWork -= new DoWorkEventHandler(RefreshFiles_DoWork);
			FrmLibraryMaint.PublishErrors();
		}

		#endregion Refresh Library Options

		#region Refresh Path Options

		/// <summary>
		/// Refreshes the media library for the highlighted path with the specified parameters.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnRefreshPath_Click(object sender, EventArgs e)
		{
			foreach (string sPath in m_lbxPaths.SelectedItems)
			{
				if (!Directory.Exists(sPath))
				{
					MessageBox.Show("Cannot refresh library.  The following path is not valid: " + sPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}

			if (m_rbnRefreshPathAudio.Checked)
			{
				// Full refreshes everything to calculate new audio hashes.  This means deleting all data from the paths and regenerating it all.
				// Files added manually will be individually refreshed.
				DialogResult result = MessageBox.Show("Are you sure you want to completely refresh all data for the highlighted paths?  All files will be fully inspected with audio hashes recalculated.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (result != DialogResult.Yes)
				{
					return;
				}

				this.UseWaitCursor = true;
				m_dtStartTime = DateTime.Now;
				m_bDoingWork = false;
				m_lbxPaths.Items.Add(m_txtPath.Text);

				MediaLibrary.AddPath(m_txtPath.Text);

				FrmMain.Worker.DoWork += new DoWorkEventHandler(RefreshPathAudio_DoWork);
				FrmMain.Worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(Worker_RunWorkerCompleted);
				FrmMain.Worker.RunWorkerAsync();
				this.UseWaitCursor = false;
			}
			else if (m_rbnRefreshPathTags.Checked)
			{
				// Adds new files, removes missing files, and refreshes tags for existing files.  Does not recalculate the audio hashes.
				DialogResult result = MessageBox.Show("Are you sure you want to refresh data for the highlighted paths?  New files will be added, missing files will be removed, and existing files will have tags refreshed.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (result != DialogResult.Yes)
				{
					return;
				}

				this.UseWaitCursor = true;
				m_dtStartTime = DateTime.Now;
				m_bDoingWork = false;
				FrmMain.Worker.DoWork += new DoWorkEventHandler(RefreshPathTags_DoWork);
				FrmMain.Worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(Worker_RunWorkerCompleted);
				FrmMain.Worker.RunWorkerAsync();
				this.UseWaitCursor = false;
			}
			else // if (m_rbnRefreshPathFiles.Checked)
			{
				// Do not refresh audio hashes or tags.  Just add new files and remove deleted files.
				DialogResult result = MessageBox.Show("Are you sure you want to update the highlighted paths?  New files will be added, and missing files will be removed, but no tags will be refreshed.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (result != DialogResult.Yes)
				{
					return;
				}

				this.UseWaitCursor = true;
				m_dtStartTime = DateTime.Now;
				m_bDoingWork = false;
				FrmMain.Worker.DoWork += new DoWorkEventHandler(RefreshPathFiles_DoWork);
				FrmMain.Worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(Worker_RunWorkerCompleted);
				FrmMain.Worker.RunWorkerAsync();
				this.UseWaitCursor = false;
			}
		}

		/// <summary>
		/// Full refreshes everything in the highlighted paths to calculate new audio hashes.  This means deleting all data from the paths and regenerating it all.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void RefreshPathAudio_DoWork(object sender, DoWorkEventArgs e)
		{
			m_nGroupNo = 1;
			m_nGroups = m_lbxPaths.Items.Count;
			foreach (string sPath in m_lbxPaths.SelectedItems)
			{
				MediaLibrary.ReloadLibraryForPath(this, sPath);
				m_nGroupNo++;
			}

			FrmMain.Worker.DoWork -= new DoWorkEventHandler(RefreshAudio_DoWork);
			FrmLibraryMaint.PublishErrors();
		}

		/// <summary>
		/// Refreshes the highlighted paths, adding new files, removing those that are missing, and refreshing tags (but not inspecting the audio data itself).
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void RefreshPathTags_DoWork(object sender, DoWorkEventArgs e)
		{
			m_nGroupNo = 1;
			m_nGroups = m_lbxPaths.Items.Count;
			foreach (string sPath in m_lbxPaths.SelectedItems)
			{
				MediaLibrary.RefreshLibraryForPath(this, sPath, true);
				m_nGroupNo++;
			}

			FrmMain.Worker.DoWork -= new DoWorkEventHandler(RefreshTags_DoWork);
			FrmLibraryMaint.PublishErrors();
		}

		/// <summary>
		/// Does a fast refresh of the highlighted paths, adding new files, and removing those that are missing, but not updating existing files.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void RefreshPathFiles_DoWork(object sender, DoWorkEventArgs e)
		{
			m_nGroupNo = 1;
			m_nGroups = m_lbxPaths.Items.Count;
			foreach (string sPath in m_lbxPaths.SelectedItems)
			{
				MediaLibrary.RefreshLibraryForPath(this, sPath, false);
				m_nGroupNo++;
			}

			FrmMain.Worker.DoWork -= new DoWorkEventHandler(RefreshFiles_DoWork);
			FrmLibraryMaint.PublishErrors();
		}

		#endregion Refresh Path Options

		#region Remove From Library

		/// <summary>
		/// Deletes everything from the library.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnDeleteAll_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Are you sure you want to delete everything from the library?  This is irreversable.  (No files will be deleted.)", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result != DialogResult.Yes)
			{
				return;
			}

			MediaLibrary.DeleteLibrary();
		}

		/// <summary>
		/// Deletes all results displayed in the library search results window from the library.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnDeleteResults_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Are you sure you want to delete all queried results from the library?  This is irreversable.  (No files will be deleted.)", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
		/// Deletes everything in the media library for the higlighted paths.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnRemovePath_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Are you sure you want to delete everything from the library for the highlighted paths above?  This is irreversable.  (No files will be deleted.)", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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

		#endregion Remove From Library

		#region Library Tools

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
		/// Tells the media library to optimize its data storage for optimal file size and performance.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnOptimize_Click(object sender, EventArgs e)
		{
			MediaLibrary.OptimizeLibrary();
		}

		#endregion Library Tools

		#region Handle Dropping Files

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
				m_dtStartTime = DateTime.Now;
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

		#endregion Handle Dropping Files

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
			TimeSpan ts = DateTime.Now - m_dtStartTime;
			FrmLibraryMaint.ProgressStatus = "Finished in " + MediaUtil.MSToTime((int)ts.TotalMilliseconds);
			m_bDoingWork = false;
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
				FrmLibraryMaint.ProgressStatus = FrmLibraryMaint.DefaultStatus;
				m_bDoingWork = false;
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