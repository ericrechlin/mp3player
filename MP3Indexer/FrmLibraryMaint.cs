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
	public partial class FrmLibraryMaint : Form
	{
		private string m_sLastWhereClause;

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
		}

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

			MediaLibrary.AddPathToLibrary(m_txtPath.Text, false);
			this.UseWaitCursor = false;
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
				string[] asFileDropped = (string[])e.Data.GetData(DataFormats.FileDrop);
				foreach (string sFileDropped in asFileDropped)
				{
					if (Directory.Exists(sFileDropped))
					{
						MediaLibrary.AddPathToLibrary(sFileDropped, false);
					}
					else
					{
						MediaLibrary.AddFileToLibrary(sFileDropped, true, true);
					}
				}
				this.UseWaitCursor = false;
				FrmLibraryMaint.PublishErrors();
			}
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
			foreach (string sPath in m_lbxPaths.Items)
			{
				MediaLibrary.ReloadLibraryForPath(sPath);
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
			foreach (string sPath in m_lbxPaths.Items)
			{
				MediaLibrary.RefreshLibraryForPath(sPath);
			}

			MediaLibrary.RemoveMissing(false);
			this.UseWaitCursor = false;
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
			foreach (string sPath in m_lbxPaths.SelectedItems)
			{
				MediaLibrary.ReloadLibraryForPath(sPath);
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
			foreach (string sPath in m_lbxPaths.SelectedItems)
			{
				MediaLibrary.RefreshLibraryForPath(sPath);
				MediaLibrary.RemoveMissing(false, sPath);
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
				MediaLibrary.DeleteLibrary("FILENAME like " + MediaLibrary.FormatSQL(sPath, true));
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

	}
}