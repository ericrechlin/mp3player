// Copyright 2013-2016 Eric Rechlin
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace MP3Player
{
	public partial class FrmMain : Form
	{
		private ListViewColumnSorter m_lvwColumnSorter;
		private bool m_bDraggingFromLibrary = false;
		private string m_sLastWhereClause = "1 = 0";
		private Point m_ptFullLocation;
		private Point m_ptCompactLocation;
		private PnlWindowShade m_pnlWindowShade;
		private string[] m_asArgs;
		private NotifyIcon m_trayIcon = new NotifyIcon();
		private ContextMenuStrip m_mnuMain = new ContextMenuStrip();
		private string m_sTypedChars = string.Empty;
		private Timer m_tmrTyping = new Timer();

		public event EventHandler PlaylistChanged;

		public static BackgroundWorker Worker = new BackgroundWorker();
		private static Icon m_icon;
		public static string FlaggedClause = "1 = 0"; // "FILENAME like '%Assorted Music%'";

		public FrmMain(string[] asArgs)
		{
			InitializeComponent();

			m_icon = this.Icon;

			m_lvwColumnSorter = new ListViewColumnSorter();
			m_lvLibrary.SetSortIcon(m_lvwColumnSorter.SortColumn, SortOrder.Ascending);

			m_asArgs = asArgs;

			BuildMenus();

			m_trayIcon.MouseClick += new MouseEventHandler(m_trayIcon_MouseClick);
			this.PlaylistChanged += new EventHandler(FrmMain_PlaylistChanged);
			m_lvLibrary.ColumnHeaderContextMenuShowing += new EventHandler<EventArgs>(m_lvLibrary_ColumnHeaderContextMenuShowing);
			m_lvLibrary.ContextMenuShowing += new EventHandler<EventArgs>(m_lvLibrary_ContextMenuShowing);
			m_lvPlaylist.ColumnHeaderContextMenuShowing += new EventHandler<EventArgs>(m_lvPlaylist_ColumnHeaderContextMenuShowing);
			m_lvPlaylist.ContextMenuShowing += new EventHandler<EventArgs>(m_lvPlaylist_ContextMenuShowing);

			// Let the user wait up to a second between typing keys for jumping to a library item
			m_tmrTyping.Tick += new EventHandler(m_tmrTyping_Tick);
			m_tmrTyping.Interval = 1000;

			m_pnlPlayer1.MainForm = this;
		}

		#region Helper Methods

		/// <summary>
		/// Sets up all the context menus.
		/// </summary>
		private void BuildMenus()
		{
			// Main menu
			ToolStripMenuItem mi = new ToolStripMenuItem("Library Maintenance...");
			mi.Click += new EventHandler(m_miLibraryMaint_Click);
			m_mnuMain.Items.Add(mi);

			mi = new ToolStripMenuItem("Settings...");
			mi.Click += new EventHandler(m_miSettings_Click);
			m_mnuMain.Items.Add(mi);

			mi = new ToolStripMenuItem("Open MP3 File...");
			mi.Click += new EventHandler(m_miOpenMP3File_Click);
			m_mnuMain.Items.Add(mi);

			mi = new ToolStripMenuItem("Load Playlist...");
			mi.Click += new EventHandler(m_miLoadPlaylist_Click);
			m_mnuMain.Items.Add(mi);

			mi = new ToolStripMenuItem("Save Playlist As...");
			mi.Click += new EventHandler(m_miSavePlaylist_Click);
			m_mnuMain.Items.Add(mi);

			mi = new ToolStripMenuItem("View/Edit Metadata");
			mi.Click += new EventHandler(m_btnMetadata_Click);
			m_mnuMain.Items.Add(mi);

			// Tray menu
			m_trayIcon.ContextMenuStrip = new ContextMenuStrip();
			mi = new ToolStripMenuItem("Play");
			mi.Click += new EventHandler(miTrayPlay_Click);
			m_trayIcon.ContextMenuStrip.Items.Add(mi);

			mi = new ToolStripMenuItem("Pause");
			mi.Click += new EventHandler(miTrayPause_Click);
			m_trayIcon.ContextMenuStrip.Items.Add(mi);

			mi = new ToolStripMenuItem("Stop");
			mi.Click += new EventHandler(miTrayStop_Click);
			m_trayIcon.ContextMenuStrip.Items.Add(mi);

			mi = new ToolStripMenuItem("Next Track");
			mi.Click += new EventHandler(miTrayNext_Click);
			m_trayIcon.ContextMenuStrip.Items.Add(mi);

			mi = new ToolStripMenuItem("Previous Track");
			mi.Click += new EventHandler(miTrayPrevious_Click);
			m_trayIcon.ContextMenuStrip.Items.Add(mi);
		}

		/// <summary>
		/// Leaves compact (windowshade) mode, restoring the full window.
		/// </summary>
		public void RestoreFullWindow()
		{
			MediaUtil.Settings.DefaultCompactSize = this.Size;
			MediaUtil.Settings.DefaultCompactLocation = this.Location;
			m_pnlWindowShade.Visible = false;
			this.FormBorderStyle = FormBorderStyle.Sizable;
			m_ptCompactLocation = this.Location;
			SetWindowLocationSafely(m_ptFullLocation);
			this.Size = MediaUtil.Settings.DefaultFullSize;
			m_pnlMain.Visible = true;
			this.TopMost = false;
		}

		public void MakePlaylistItemVisible(ListViewItem item)
		{
			// Scroll to the item being played.  TODO: Make this configurable?
			m_lvPlaylist.EnsureVisible(item.Index);
		}

		/// <summary>
		/// Sets the location of this form to the given location, unless that's off screen, in which case
		/// it moves it to the upper left corner.
		/// </summary>
		/// <param name="ptFullLocation"></param>
		private void SetWindowLocationSafely(Point ptFullLocation)
		{
			SetWindowLocationSafely(ptFullLocation, new Point(0, 0));
		}

		/// <summary>
		/// Sets the location of this form to the given location, unless that's off screen, in which case
		/// it moves it to the given fail-safe location.
		/// </summary>
		/// <param name="ptFullLocation"></param>
		/// <param name="ptFailSafeLocation"></param>
		private void SetWindowLocationSafely(Point ptFullLocation, Point ptFailSafeLocation)
		{
			Point ptLoc = ptFullLocation;

			// Make sure the upper left corner will be visible in one of our screens
			bool bIsInsideBounds = false;
			foreach (Screen s in Screen.AllScreens)
			{
				bIsInsideBounds = s.Bounds.Contains(ptLoc);
				if (bIsInsideBounds)
				{
					break;
				}
			}

			// If not in a valid screen location, put it in the upper left corner
			if (!bIsInsideBounds)
			{
				ptLoc = ptFailSafeLocation;
			}

			this.Location = ptLoc;
		}

		private ListViewItem AddLibraryItemToPlaylist(ListViewItem item)
		{
			return AddLibraryItemToPlaylist(item, m_lvPlaylist.Items.Count);
		}

		private ListViewItem AddLibraryItemToPlaylist(ListViewItem item, int nPosition)
		{
			TrackInfo t = item.Tag as TrackInfo;
			ListViewItem itemNew = MediaUtil.GetPlaylistListViewItem(t);
			if (MediaUtil.Settings.RefreshPlaylistAdd)
			{
				MediaUtil.RefreshPlaylistListViewItem(MediaUtil.GetTrackInfoForFile(t.File), itemNew);
				FrmLibraryMaint.PublishErrors();
			}
			m_lvPlaylist.Items.Insert(nPosition, itemNew);
			return itemNew;
		}

		private void AddLibraryItemsToPlaylist(IEnumerable items)
		{
			List<ListViewItem> itemsToAdd = new List<ListViewItem>();
			foreach (ListViewItem item in items)
			{
				TrackInfo t = item.Tag as TrackInfo;
				ListViewItem itemNew = MediaUtil.GetPlaylistListViewItem(t);
				if (MediaUtil.Settings.RefreshPlaylistAdd)
				{
					MediaUtil.RefreshPlaylistListViewItem(MediaUtil.GetTrackInfoForFile(t.File), itemNew);
				}
				itemsToAdd.Add(itemNew);
			}

			m_lvPlaylist.Items.AddRange(itemsToAdd.ToArray());

			FrmLibraryMaint.PublishErrors();
		}

		/// <summary>
		/// Sets all playlist numbers to the right values
		/// </summary>
		private void ReindexPlaylist()
		{
			int n = 0;
			long nDuration = 0;
			foreach (ListViewItem item in m_lvPlaylist.Items)
			{
				item.Text = (++n).ToString();
				nDuration += ((TrackInfo)item.Tag).Duration.HasValue ? ((TrackInfo)item.Tag).Duration.Value : 0;
			}

			m_lblPlaylistDetails.Text = "Playlist: " + n + " tracks totaling " + MediaUtil.MSToTimeDays(nDuration);
		}

		/// <summary>
		/// Removes any selected items from the playlist and focuses the next available item.
		/// </summary>
		private void DeleteSelectedPlaylistItems()
		{
			if (m_lvPlaylist.SelectedItems.Count > 500)
			{
				// This is really slow to repaint if there are a lot, so hide it if deleting more than 500
				m_lvPlaylist.Visible = false;
			}

			foreach (ListViewItem item in m_lvPlaylist.SelectedItems)
			{
				m_lvPlaylist.Items.Remove(item);
			}

			m_lvPlaylist.Visible = true;

			if (m_lvPlaylist.FocusedItem != null)
			{
				m_lvPlaylist.FocusedItem.Selected = true;
			}

			OnPlaylistChanged(new EventArgs());
		}

		#endregion Helper Methods

		#region Properties

		public static Icon ApplicationIcon
		{
			get { return m_icon; }
		}

		public PnlPlayer CurrentPlayer
		{
			get { return m_pnlPlayer1; }
		}

		public PnlWindowShade WindowShade
		{
			get { return m_pnlWindowShade; }
		}

		public NotifyIcon TrayIcon
		{
			get { return m_trayIcon; }
		}

		public PictureBox AlbumArt
		{
			get { return m_pbAlbumArt; }
		}

		public bool HasNextSong
		{
			get
			{
				int nIndex = m_lvPlaylist.Items.IndexOf(this.CurrentPlayer.Current);
				return nIndex < m_lvPlaylist.Items.Count - 1;
			}
		}

		public ListViewItem NextSong
		{
			get
			{
				int nIndex = m_lvPlaylist.Items.IndexOf(this.CurrentPlayer.Current);
				return m_lvPlaylist.Items[nIndex + 1];
			}
		}

		public bool HasPreviousSong
		{
			get
			{
				int nIndex = m_lvPlaylist.Items.IndexOf(this.CurrentPlayer.Current);
				return nIndex > 0;
			}
		}

		public ListViewItem PreviousSong
		{
			get
			{
				int nIndex = m_lvPlaylist.Items.IndexOf(this.CurrentPlayer.Current);
				return m_lvPlaylist.Items[nIndex - 1];
			}
		}

		#endregion Properties

		#region Windows 7 Taskbar

		//[DllImport("dwmapi.dll", PreserveSig = true)]
		//internal static extern int DwmSetWindowAttribute(IntPtr hwnd, uint dwAttributeToSet, IntPtr pvAttributeValue, uint cbAttribute);
		
		//[DllImport("dwmapi.dll")]
		//public static extern int DwmSetIconicThumbnail(IntPtr hwnd, IntPtr hbmp, uint dwSITFlags);

		//internal const int ForceIconicRepresentation = 7;
		//internal const int HasIconicBitmap = 10;

		///// <summary>
		///// Call this method to either enable custom previews on the taskbar (second argument as true)
		///// or to disable (second argument as false). If called with True, the method will call DwmSetWindowAttribute
		///// for the specific window handle and let DWM know that we will be providing a custom bitmap for the thumbnail
		///// as well as Aero peek.
		///// </summary>
		///// <param name="hwnd"></param>
		///// <param name="enable"></param>
		//internal static void EnableCustomWindowPreview(IntPtr hwnd, bool enable)
		//{
		//    IntPtr t = Marshal.AllocHGlobal(4);
		//    Marshal.WriteInt32(t, enable ? 1 : 0);

		//    try
		//    {
		//        int rc = DwmSetWindowAttribute(hwnd, HasIconicBitmap, t, 4);
		//        if (rc != 0)
		//        {
		//            throw Marshal.GetExceptionForHR(rc);
		//        }

		//        rc = DwmSetWindowAttribute(hwnd, ForceIconicRepresentation, t, 4);
		//        if (rc != 0)
		//        {
		//            throw Marshal.GetExceptionForHR(rc);
		//        }
		//    }
		//    finally
		//    {
		//        Marshal.FreeHGlobal(t);
		//    }
		//}

		ITaskbarList3 CLSID_TaskbarList;

		[Guid("ea1afb91-9e28-4b86-90e9-9e9f8a5eefaf"),
		InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		interface ITaskbarList3
		{
			[PreserveSig]
			void HrInit();
			[PreserveSig]
			void AddTab(IntPtr hWnd);
			[PreserveSig]
			void DeleteTab(IntPtr hWnd);
			[PreserveSig]
			void ActivateTab(IntPtr hWnd);
			[PreserveSig]
			void SetActiveAlt(IntPtr hWnd);
			[PreserveSig]
			void MarkFullscreenWindow(IntPtr hWnd, int fFullscreen);
			[PreserveSig]
			void SetProgressValue(IntPtr hWnd, ulong ullCompleted, ulong ullTotal);
			[PreserveSig]
			void SetProgressState(IntPtr hWnd, uint tbpFlags);
			[PreserveSig]
			void RegisterTab(IntPtr hWndTab, IntPtr hWndMDI);
			[PreserveSig]
			void UnregisterTab(IntPtr hWndTab);
			[PreserveSig]
			void SetTabOrder(IntPtr hWndTab, IntPtr hWndInsertBefore);
			[PreserveSig]
			void SetTabActive(IntPtr hWndTab, IntPtr hWndMDI, UInt32 tbatFlags);
			[PreserveSig]
			void ThumbBarAddButtons(IntPtr hWnd, uint cButtons, [MarshalAs(UnmanagedType.LPArray)] uint[] pButton);
			[PreserveSig]
			void ThumbBarUpdateButtons(IntPtr hWnd, uint cButtons, [MarshalAs(UnmanagedType.LPArray)] uint[] pButton);
			[PreserveSig]
			void ThumbBarSetImageList(IntPtr hWnd, IntPtr himl);
			[PreserveSig]
			void SetOverlayIcon(IntPtr hWnd, IntPtr hIcon, string pszDescription);
			[PreserveSig]
			void SetThumbnailTooltip(IntPtr hWnd, string pszTip);
			[PreserveSig]
			void SetThumbnailClip(IntPtr hWnd, ref RECT prcClip);
		}

		internal struct RECT
		{
			public int left;
			public int top;
			public int right;
			public int bottom;

			public RECT(int left, int top, int right, int bottom)
			{
				this.left = left;
				this.top = top;
				this.right = right;
				this.bottom = bottom;
			}
		}

		internal void SetTaskbarPaused()
		{
			if (Environment.OSVersion.Version.Major >= 6)
			{
				CLSID_TaskbarList.SetProgressState(base.Handle, (uint)8);
			}
		}

		internal void SetTaskbarStopped()
		{
			if (Environment.OSVersion.Version.Major >= 6)
			{
				CLSID_TaskbarList.SetProgressState(base.Handle, (uint)0);
			}
		}

		internal void SetTaskbarPlaying()
		{
			if (Environment.OSVersion.Version.Major >= 6)
			{
				CLSID_TaskbarList.SetProgressState(base.Handle, (uint)2);
			}
		}

		internal void SetTaskbarProgress(int nPlayed, int nTotal)
		{
			if (Environment.OSVersion.Version.Major >= 6)
			{
				CLSID_TaskbarList.SetProgressValue(base.Handle, (ulong)nPlayed, (ulong)nTotal);
			}
		}

		#endregion Windows 7 Taskbar

		#region Event Triggers

		protected virtual void OnPlaylistChanged(EventArgs e)
		{
			if (PlaylistChanged != null)
			{
				PlaylistChanged(this, e);
			}
		}

		#endregion Event Triggers

		#region Event Handlers

		#region Form Overrides

		protected override void WndProc(ref Message m)
		{
			if (m.Msg == WindowsShell.WM_HOTKEY)
			{
				if (this.CurrentPlayer.CanPlay)
				{
					this.CurrentPlayer.Play();
				}
				else if (this.CurrentPlayer.CanPause)
				{
					this.CurrentPlayer.Pause();
				}
			}
			else if (m.Msg == WindowsShell.WM_SHOWME)
			{
				ShowThisWindow();
			}
			else if (m.Msg == WindowsShell.WM_COPYDATA)
			{
				// Get the COPYDATASTRUCT struct from lParam.
				WindowsShell.COPYDATASTRUCT cds = (WindowsShell.COPYDATASTRUCT)m.GetLParam(typeof(WindowsShell.COPYDATASTRUCT));
				if (cds.cbData == Marshal.SizeOf(typeof(WindowsShell.IPCStruct)))
				{
					// Marshal the data from the unmanaged memory block to an IPCStruct managed struct.
					WindowsShell.IPCStruct myStruct = (WindowsShell.IPCStruct)Marshal.PtrToStructure(cds.lpData, typeof(WindowsShell.IPCStruct));

					string[] asArgs = myStruct.Message.Split('\n');
					HandleCommandLineParameters(asArgs);
				}
			}
			//if (m.Msg == WindowsShell.WM_DWMSENDICONICTHUMBNAIL)
			//{
			//    m_pbAlbumArt.Image = MediaUtil.ShrinkToFit(m_imgCurrent, m_pbAlbumArt.Width, m_pbAlbumArt.Height);
			//    Bitmap bmp = m_imgCurrent as Bitmap;
			//    IntPtr hBitmap = bmp.GetHbitmap();
			//    EnableCustomWindowPreview(this.Handle, true);
			//    int rc = DwmSetIconicThumbnail(this.Handle, hBitmap, (uint)1);
			//}

			base.WndProc(ref m);
		}

		/// <summary>
		/// Handles global key shortcuts
		/// </summary>
		/// <param name="msg"></param>
		/// <param name="keyData"></param>
		/// <returns></returns>
		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == (Keys.Alt | Keys.D3))
			{
				m_btnMetadata_Click(null, null);
				return true;
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		#endregion Form Overrides

		#region Searching

		private void m_btnSearch_Click(object sender, EventArgs e)
		{
			m_lvLibrary.Items.Clear();
			string sFlagged = FrmMain.FlaggedClause;
			string sSQL = "select T.*, coalesce(P.PLAYCOUNT, 0) as PLAYCOUNT, P.LASTPLAY, case when " + sFlagged + " then 1 else 0 end as FLAGGED from TRACKS T left join PLAYS P on T.HASH = P.HASH ";

			SearchFields fields = (m_chkTitle.Checked ? SearchFields.Title : SearchFields.None) |
				(m_chkArtist.Checked ? SearchFields.Artist : SearchFields.None) |
				(m_chkAlbum.Checked ? SearchFields.Album : SearchFields.None) |
				//(m_chkAlbumArtist.Checked ? SearchFields.AlbumArtist : SearchFields.None) |
				//(m_chkFilename.Checked ? SearchFields.Filename : SearchFields.None) |
				(m_chkYear.Checked ? SearchFields.Year : SearchFields.None) |
				(m_chkGenre.Checked ? SearchFields.Genre : SearchFields.None);
			string sWhere = MediaLibrary.BuildQueryString(m_txtSearch.Text, fields);

			m_sLastWhereClause = sWhere;
			sSQL += sWhere + " order by T.ARTIST, T.ALBUM, cast(T.TRACK as decimal(10)), T.TITLE";

			this.Cursor = Cursors.WaitCursor;
			DateTime dtStart = DateTime.Now;

			m_lvLibrary.ListViewItemSorter = null;
			try
			{
				using (DbDataReader reader = MediaLibrary.ExecuteReader(sSQL))
				{
					List<ListViewItem> items = new List<ListViewItem>();
					while (reader.Read())
					{
						TrackInfo t = new TrackInfo();
						t.Artist = reader["ARTIST"].ToString();
						t.Album = reader["ALBUM"].ToString();
						t.Title = reader["TITLE"].ToString();
						t.Track = reader["TRACK"].ToString();
						t.Hash = reader["HASH"].ToString();
						t.PlayCount = Convert.ToInt32(reader["PLAYCOUNT"]);
						t.Flagged = reader["FLAGGED"].ToString() != "0";
						if (reader["YEAR"] == DBNull.Value)
						{
							t.Year = null;
						}
						else
						{
							t.Year = Convert.ToInt32(reader["YEAR"]);
						}
						if (reader["BITRATE"] == DBNull.Value)
						{
							t.BitRate = 0;
						}
						else
						{
							t.BitRate = Convert.ToInt32(reader["BITRATE"]);
						}

						if (reader["DURATION"] != DBNull.Value)
						{
							t.Duration = Convert.ToInt32(reader["DURATION"]);
						}

						if (reader["LASTPLAY"] != DBNull.Value)
						{
							t.LastPlay = Convert.ToDateTime(reader["LASTPLAY"]);
						}

						string sFile = reader["FILENAME"].ToString();
						t.File = sFile;

						ListViewItem lvi = MediaUtil.GetLibraryListViewItem(t);
						items.Add(lvi);
					}

					// Add them all at once so it isn't repainted on each add (10x performance improvement)
					m_lvLibrary.Items.AddRange(items.ToArray());
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			m_lvLibrary.ListViewItemSorter = m_lvwColumnSorter;
			TimeSpan tsElapsed = DateTime.Now - dtStart;
			m_lblResultsInfo.Text = m_lvLibrary.Items.Count + " results found in " + tsElapsed.TotalSeconds.ToString("0.00") + " seconds";
			this.Cursor = Cursors.Default;
		}

		#endregion Searching

		#region Tray Icon Handlers

		private void miTrayPlay_Click(object sender, EventArgs e)
		{
			if (this.CurrentPlayer.CanPlay)
			{
				this.CurrentPlayer.Play();
			}
		}

		private void miTrayPause_Click(object sender, EventArgs e)
		{
			if (this.CurrentPlayer.CanPause)
			{
				this.CurrentPlayer.Pause();
			}
		}

		private void miTrayStop_Click(object sender, EventArgs e)
		{
			if (this.CurrentPlayer.CanStop)
			{
				this.CurrentPlayer.Stop();
			}
		}

		private void miTrayNext_Click(object sender, EventArgs e)
		{
			if (this.CurrentPlayer.CanNextTrack)
			{
				this.CurrentPlayer.Next();
			}
		}

		private void miTrayPrevious_Click(object sender, EventArgs e)
		{
			if (this.CurrentPlayer.CanPreviousTrack)
			{
				this.CurrentPlayer.Previous();
			}
		}

		private void m_trayIcon_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				if (this.WindowState == FormWindowState.Minimized)
				{
					this.WindowState = FormWindowState.Normal;
				}
				else
				{
					this.WindowState = FormWindowState.Minimized;
				}
			}
		}

		#endregion Tray Icon Handlers

		#region Playlist Event Handlers

		/// <summary>
		/// Makes sure the playlist is reindexed whenever something in it changes.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void FrmMain_PlaylistChanged(object sender, EventArgs e)
		{
			ReindexPlaylist();
		}

		/// <summary>
		/// Deletes the selected items from the playlist.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void miDelete_Click(object sender, EventArgs e)
		{
			DeleteSelectedPlaylistItems();
		}

		/// <summary>
		/// Clears the entire playlist.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void miPlaylistClear_Click(object sender, EventArgs e)
		{
			m_lvPlaylist.Items.Clear();
			OnPlaylistChanged(new EventArgs());
		}

		/// <summary>
		/// Shuffles the selected items from the playlist.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void miShuffle_Click(object sender, EventArgs e)
		{
			List<ListViewItem> items = new List<ListViewItem>();
			foreach (ListViewItem item in m_lvPlaylist.Items)
			{
				items.Add(item);
			}
			m_lvPlaylist.Items.Clear();

			Random rng = new Random();
			int n = items.Count;
			while (n > 1)
			{
				n--;
				int k = rng.Next(n + 1);
				ListViewItem value1 = (ListViewItem)items[k];
				ListViewItem value2 = (ListViewItem)items[n];
				items[k] = new ListViewItem();
				items[n] = new ListViewItem();
				items[k] = value2;
				items[n] = value1;
			}

			// Add them all at once so it isn't repainted on each add (10x performance improvement)
			m_lvPlaylist.Items.AddRange(items.ToArray());

			// Reindex playlist
			OnPlaylistChanged(new EventArgs());
		}

		/// <summary>
		/// Displays the metadata for the first selected item in the playlist.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void miPlaylistMetadata_Click(object sender, EventArgs e)
		{
			ListViewItem item = m_lvPlaylist.SelectedItems[0];

			FrmMetadata frm = new FrmMetadata();
			frm.Show();
			frm.AssociatedListView = m_lvPlaylist;
			frm.LoadMetadata(item);
		}

		/// <summary>
		/// Plays the selected track when the user double-clicks on the playlist.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lvPlaylist_DoubleClick(object sender, EventArgs e)
		{
			ListViewItem item = m_lvPlaylist.SelectedItems[0];

			this.CurrentPlayer.OpenMedia(item);
		}

		/// <summary>
		/// Handles the right-click event on the playlist.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lvPlaylist_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right && m_lvPlaylist.SelectedItems.Count > 0)
			{
				m_lvPlaylist.ContextMenuStrip.Show(m_lvPlaylist, new Point(e.X, e.Y));
			}
		}

		private void m_lvPlaylist_ContextMenuShowing(object sender, EventArgs e)
		{
			if (m_lvPlaylist.SelectedItems.Count > 0)
			{
				// Playlist context menu
				ContextMenuStrip mnuPlaylistBody = new ContextMenuStrip();
				ToolStripMenuItem mi = new ToolStripMenuItem("Delete");
				mi.Click += new EventHandler(miDelete_Click);
				mnuPlaylistBody.Items.Add(mi);

				mi = new ToolStripMenuItem("Clear Playlist");
				mi.Click += new EventHandler(miPlaylistClear_Click);
				mnuPlaylistBody.Items.Add(mi);

				mi = new ToolStripMenuItem("Shuffle");
				mi.Click += new EventHandler(miShuffle_Click);
				mnuPlaylistBody.Items.Add(mi);

				mi = new ToolStripMenuItem("View/Edit Metadata");
				mi.Click += new EventHandler(miPlaylistMetadata_Click);
				mnuPlaylistBody.Items.Add(mi);

				mnuPlaylistBody.Show(Control.MousePosition);
			}
		}

		/// <summary>
		/// Start deleting playlist items when the user presses Delete.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lvPlaylist_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
				DeleteSelectedPlaylistItems();
			}
		}

		/// <summary>
		/// Refreshes the playlist indexes once the user releases the Delete key.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lvPlaylist_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
				OnPlaylistChanged(new EventArgs());
			}
		}

		/// <summary>
		/// Handles key combinations pressed in the Playlist list view.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lvPlaylist_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (Control.ModifierKeys == Keys.Control && e.KeyChar == 1)
			{
				// Look for Control-A and select all if it is pressed
				this.Cursor = Cursors.WaitCursor;
				foreach (ListViewItem item in m_lvPlaylist.Items)
				{
					item.Selected = true;
				}
				e.Handled = true;
				this.Cursor = Cursors.Default;
			}
		}

		#endregion Playlist Event Handlers

		#region Library Event Handlers

		/// <summary>
		/// Displays the metadata for the first selected item in the library.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void miLibraryMetadata_Click(object sender, EventArgs e)
		{
			ListViewItem item = m_lvLibrary.SelectedItems[0];

			FrmMetadata frm = new FrmMetadata();
			frm.Show();
			frm.AssociatedListView = m_lvLibrary;
			frm.LoadMetadata(item, true);
		}

		private void m_lvLibrary_DoubleClick(object sender, EventArgs e)
		{
			PerformDefaultLibraryAction();
		}

		private void PerformDefaultLibraryAction()
		{
			if (MediaUtil.Settings.DefaultLibraryAction == PlayerSettings.Actions.Replace)
			{
				LibraryCurrentItemActionReplace();
			}
			else if (MediaUtil.Settings.DefaultLibraryAction == PlayerSettings.Actions.Play)
			{
				LibraryCurrentItemActionPlay();
			}
			else
			{
				// Default is "enqueue"
				LibraryCurrentItemActionEnqueue();
			}
		}

		/// <summary>
		/// Library action "replace"; we wipe out the playlist, add the new item to it, and immediately start playing it
		/// </summary>
		private void LibraryCurrentItemActionReplace()
		{
			m_lvPlaylist.Items.Clear();
			OnPlaylistChanged(new EventArgs());

			LibraryCurrentItemActionPlay();
		}

		/// <summary>
		/// Library action "play"; we add to the end of the playlist and immediately start playing it
		/// </summary>
		private void LibraryCurrentItemActionPlay()
		{
			if (this.CurrentPlayer.CanStop)
			{
				this.CurrentPlayer.Stop();
			}

			LibraryCurrentItemActionEnqueue();
		}

		/// <summary>
		/// Library action "enqueue" (default); we add to the end of the playlist, but only play if nothing is playing
		/// </summary>
		private void LibraryCurrentItemActionEnqueue()
		{
			ListViewItem item = m_lvLibrary.SelectedItems[0];
			ListViewItem itemNew = AddLibraryItemToPlaylist(item);

			if (this.CurrentPlayer.Media == null || !this.CurrentPlayer.Media.IsPlaying)
			{
				this.CurrentPlayer.OpenMedia(itemNew);
			}

			// Reindex playlist
			OnPlaylistChanged(new EventArgs());
		}

		private void m_lvLibrary_ColumnClick(object sender, ColumnClickEventArgs e)
		{
			// Determine if clicked column is already the column that is being sorted.
			if (e.Column == m_lvwColumnSorter.SortColumn)
			{
				// Reverse the current sort direction for this column.
				if (m_lvwColumnSorter.Order == SortOrder.Ascending)
				{
					m_lvwColumnSorter.Order = SortOrder.Descending;
				}
				else
				{
					m_lvwColumnSorter.Order = SortOrder.Ascending;
				}
			}
			else
			{
				// Set the column number that is to be sorted; default to ascending.
				m_lvwColumnSorter.SortColumn = e.Column;
				m_lvwColumnSorter.Order = SortOrder.Ascending;
			}

			// Perform the sort with these new sort options.
			m_lvLibrary.SetSortIcon(m_lvwColumnSorter.SortColumn, m_lvwColumnSorter.Order);
			m_lvLibrary.Sort();
		}

		private void miEnqueue_Click(object sender, EventArgs e)
		{
			AddLibraryItemsToPlaylist(m_lvLibrary.SelectedItems);

			// Reindex playlist
			OnPlaylistChanged(new EventArgs());
		}

		private void miLibraryDelete_Click(object sender, EventArgs e)
		{
			string sMessage;
			if (m_lvLibrary.SelectedItems.Count > 1)
			{
				sMessage = "Are you sure you want to delete these " + m_lvLibrary.SelectedItems.Count + " files, and remove them from the library if they are in one?";
			}
			else
			{
				sMessage = "Are you sure you want to delete this file, and remove it from the library if it is in one?";
			}

			DialogResult dr = MessageBox.Show(sMessage, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dr == DialogResult.Yes)
			{
				foreach (ListViewItem lvi in m_lvLibrary.SelectedItems)
				{
					try
					{
						TrackInfo t = (TrackInfo)lvi.Tag;
						FileSystem.RecycleFile(t.File);
						MediaLibrary.DeleteFile(t.File);
						m_lvLibrary.Items.Remove(lvi);
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message);
					}
				}
			}
		}

		private void m_lvLibrary_ContextMenuShowing(object sender, EventArgs e)
		{
			if (m_lvLibrary.SelectedItems.Count > 0)
			{
				// Results context menu
				ContextMenuStrip mnuLibraryBody = new ContextMenuStrip();
				ToolStripMenuItem mi = new ToolStripMenuItem("Show Containing Folder");
				mi.Click += new EventHandler(miShowFolder_Click);
				mnuLibraryBody.Items.Add(mi);

				mi = new ToolStripMenuItem("Enqueue in Playlist");
				mi.Click += new EventHandler(miEnqueue_Click);
				mnuLibraryBody.Items.Add(mi);

				mi = new ToolStripMenuItem("View/Edit Metadata");
				mi.Click += new EventHandler(miLibraryMetadata_Click);
				mnuLibraryBody.Items.Add(mi);

				mi = new ToolStripMenuItem("Remove From Library and Delete File");
				mi.Click += new EventHandler(miLibraryDelete_Click);
				mnuLibraryBody.Items.Add(mi);

				mnuLibraryBody.Show(Control.MousePosition);
			}
		}

		private void m_lvLibrary_ColumnHeaderContextMenuShowing(object sender, EventArgs e)
		{
			// Column show/hide menu
			ContextMenuStrip mnuHeader = new ContextMenuStrip();
			
			ToolStripMenuItem mi;
			foreach (ColumnHeader header in m_lvLibrary.Columns)
			{
				mi = new ToolStripMenuItem(header.Text);
				mi.Click += new EventHandler(miLibraryColumnHeader_Click);
				if (header.Width > 0)
				{
					mi.Checked = true;
				}
				mnuHeader.Items.Add(mi);
			}

			mnuHeader.Show(Control.MousePosition);
		}

		private void m_lvPlaylist_ColumnHeaderContextMenuShowing(object sender, EventArgs e)
		{
			// Column show/hide menu
			ContextMenuStrip mnuHeader = new ContextMenuStrip();
			
			ToolStripMenuItem mi;
			foreach (ColumnHeader header in m_lvPlaylist.Columns)
			{
				mi = new ToolStripMenuItem(header.Text);
				mi.Click += new EventHandler(miPlaylistColumnHeader_Click);
				if (header.Width > 0)
				{
					mi.Checked = true;
				}
				mnuHeader.Items.Add(mi);
			}

			mnuHeader.Show(Control.MousePosition);
		}

		/// <summary>
		/// Handles items on the right-click menu for columns in the Library listview.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void miLibraryColumnHeader_Click(object sender, EventArgs e)
		{
			ToolStripMenuItem mi = (ToolStripMenuItem)sender;
			foreach (ColumnHeader header in m_lvLibrary.Columns)
			{
				if (mi.Text == header.Text)
				{
					if (header.Width > 0)
					{
						// Hide the column after saving its width
						MediaUtil.Settings.SetSavedColumn(MediaUtil.Settings.LibraryColumns, header);
						header.Width = 0;
					}
					else
					{
						// Restore to last known width
						PlayerSettings.Column col = MediaUtil.Settings.GetSavedColumn(MediaUtil.Settings.LibraryColumns, PlayerSettings.DefaultLibraryColumns, header.Text, true);
						header.Width = col.Width;
					}

					break;
				}
			}
		}

		/// <summary>
		/// Handles items on the right-click menu for columns in the Playlist listview.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void miPlaylistColumnHeader_Click(object sender, EventArgs e)
		{
			ToolStripMenuItem mi = (ToolStripMenuItem)sender;
			foreach (ColumnHeader header in m_lvPlaylist.Columns)
			{
				if (mi.Text == header.Text)
				{
					if (header.Width > 0)
					{
						// Hide the column after saving its width
						MediaUtil.Settings.SetSavedColumn(MediaUtil.Settings.PlaylistColumns, header);
						header.Width = 0;
					}
					else
					{
						// Restore to last known width
						PlayerSettings.Column col = MediaUtil.Settings.GetSavedColumn(MediaUtil.Settings.PlaylistColumns, PlayerSettings.DefaultPlaylistColumns, header.Text, true);
						header.Width = col.Width;
					}

					break;
				}
			}
		}

		private void miShowFolder_Click(object sender, EventArgs e)
		{
			ListViewItem item = m_lvLibrary.SelectedItems[0];
			TrackInfo t = item.Tag as TrackInfo;
			string sPath = t.File;

			try
			{
				System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo("explorer.exe", "/select,\"" + sPath + "\"");
				System.Diagnostics.Process.Start(psi);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		/// <summary>
		/// Handles key combinations pressed in the Library list view.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lvLibrary_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (Control.ModifierKeys == Keys.Control && e.KeyChar == 1)
			{
				// Look for Control-A and select all if it is pressed
				this.Cursor = Cursors.WaitCursor;
				foreach (ListViewItem item in m_lvLibrary.Items)
				{
					item.Selected = true;
				}
				e.Handled = true;
				this.Cursor = Cursors.Default;
			}
			else if (e.KeyChar == Convert.ToChar(Keys.Return))
			{
				PerformDefaultLibraryAction();
				e.Handled = true;
			}
			else if (e.KeyChar.ToString().Length > 0)
			{
				string sKey = e.KeyChar.ToString().ToUpper();

				if (m_tmrTyping.Enabled)
				{
					m_tmrTyping.Stop();
					m_sTypedChars += sKey;
				}
				else
				{
					m_sTypedChars = sKey;
				}
				m_tmrTyping.Start();

				for (int i = 0; i < m_lvLibrary.Items.Count; i++)
				{
					ListViewItem item = m_lvLibrary.Items[i];
					string sTitle = item.SubItems[m_lvwColumnSorter.SortColumn].Text.ToUpper();
					if (sTitle.StartsWith(m_sTypedChars))
					{
						m_lvLibrary.SelectedItems.Clear();
						item.Selected = true;
						m_lvLibrary.EnsureVisible(i);
						e.Handled = true;
						return;
					}
				}
			}
		}

		/// <summary>
		/// Timeout has occurred for typing text to jump to a file so stop counting.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_tmrTyping_Tick(object sender, EventArgs e)
		{
			m_tmrTyping.Stop();
		}

		#endregion Library Event Handlers

		#region Other Main Form Handlers

		/// <summary>
		/// Searches when the user presses Enter in any search field.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_txtSearch_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == Convert.ToChar(Keys.Return))
			{
				m_btnSearch.PerformClick();
			}
		}

		/// <summary>
		/// Displays the media library maintenance screen.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_miLibraryMaint_Click(object sender, EventArgs e)
		{
			FrmLibraryMaint frm = new FrmLibraryMaint(m_sLastWhereClause);
			frm.ShowDialog();
		}

		/// <summary>
		/// Show the whole image in the window if it isn't already, otherwise shrink back down.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_pbAlbumArt_Click(object sender, EventArgs e)
		{
			if (this.CurrentPlayer.Image == null || (this.CurrentPlayer.Image.Width <= m_pbAlbumArt.Width && this.CurrentPlayer.Image.Height <= m_pbAlbumArt.Height))
			{
				return;
			}

			// Make a picture box as big as the image, but no bigger than the window
			PictureBox pb = new PictureBox();
			pb.Width = this.CurrentPlayer.Image.Width > this.ClientSize.Width ? this.ClientSize.Width : this.CurrentPlayer.Image.Width;
			pb.Height = this.CurrentPlayer.Image.Height > this.ClientSize.Height ? this.ClientSize.Height : this.CurrentPlayer.Image.Height;

			pb.Image = MediaUtil.ShrinkToFit(this.CurrentPlayer.Image, pb.Width, pb.Height);

			if (pb.Image.Width < pb.Width)
			{
				pb.Width = pb.Image.Width;
			}

			if (pb.Image.Height < pb.Height)
			{
				pb.Height = pb.Image.Height;
			}

			// Put it in the lower right corner
			Point p = new Point(pb.Width > this.ClientSize.Width ? 0 : this.ClientSize.Width - pb.Width,
				pb.Height > this.ClientSize.Height ? 0 : this.ClientSize.Height - pb.Height);
			pb.Location = p;

			pb.Click += new EventHandler(pb_Click);
			this.Controls.Add(pb);
			pb.BringToFront();
		}

		/// <summary>
		/// Remove the picture box once clicked.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void pb_Click(object sender, EventArgs e)
		{
			PictureBox pb = (PictureBox)sender;
			this.Controls.Remove(pb);
		}

		/// <summary>
		/// Resize the album art to fit the picture box.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_pbAlbumArt_SizeChanged(object sender, EventArgs e)
		{
			if (this.CurrentPlayer.Image != null)
			{
				m_pbAlbumArt.Image = MediaUtil.ShrinkToFit(this.CurrentPlayer.Image, m_pbAlbumArt.Width, m_pbAlbumArt.Height);
			}
		}

		/// <summary>
		/// Changes the GUI to a compact window (window shade mode).
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnCompact_Click(object sender, EventArgs e)
		{
			MediaUtil.Settings.DefaultFullSize = this.Size;
			m_ptFullLocation = this.Location;

			m_pnlMain.Visible = false;
			this.FormBorderStyle = FormBorderStyle.None;
			this.Size = MediaUtil.Settings.DefaultCompactSize;
			this.WindowState = FormWindowState.Normal;

			m_ptCompactLocation = MediaUtil.Settings.DefaultCompactLocation;
			SetWindowLocationSafely(m_ptCompactLocation);
			m_pnlWindowShade.Left = 0;
			m_pnlWindowShade.Top = 0;
			m_pnlWindowShade.Dock = DockStyle.Fill;
			m_pnlWindowShade.Visible = true;

			if (MediaUtil.Settings.AlwaysOnTopCompact)
			{
				this.TopMost = true;
			}
			this.TransparencyKey = Color.Cyan;
		}

		/// <summary>
		/// Displays the metadata screen to allow viewing and editing of the full ID3 tag information.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnMetadata_Click(object sender, EventArgs e)
		{
			if (this.CurrentPlayer.Current != null)
			{
				FrmMetadata frm = new FrmMetadata();
				frm.Show();
				frm.AssociatedListView = m_lvPlaylist;
				frm.LoadMetadata(this.CurrentPlayer.Current);
			}
		}

		/// <summary>
		/// Displays a popup menu
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		public void m_btnMenu_Click(object sender, EventArgs e)
		{
			Control ctrlSender = sender as Control;
			m_mnuMain.Show(m_pnlMain, new Point(ctrlSender.Left, ctrlSender.Bottom));
		}

		/// <summary>
		/// Prompts the user to choose a playlist to load.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_miLoadPlaylist_Click(object sender, EventArgs e)
		{
			OpenFileDialog ofd = new OpenFileDialog();
			ofd.Filter = "Playlist Files (*.m3u; *.m3u8)|*.m3u;*.m3u8|All Files (*.*)|*.*";
			ofd.RestoreDirectory = true;

			if (ofd.ShowDialog() == DialogResult.OK)
			{
				List<TrackInfo> playList = PlaylistUtil.LoadPlaylist(ofd.FileName);
				List<ListViewItem> items = new List<ListViewItem>();
				foreach (TrackInfo t in playList)
				{
					items.Add(MediaUtil.GetPlaylistListViewItem(t));
				}

				m_lvPlaylist.Items.Clear();
				m_lvPlaylist.Items.AddRange(items.ToArray());

				// Reindex playlist
				OnPlaylistChanged(new EventArgs());

				RefreshPlaylistAsync();
			}
		}

		/// <summary>
		/// Prompts the user to choose a file to which to save the playlist.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_miSavePlaylist_Click(object sender, EventArgs e)
		{
			SaveFileDialog sfd = new SaveFileDialog();
			sfd.Filter = "Playlist Files (*.m3u8)|*.m3u8|All Files (*.*)|*.*";
			sfd.RestoreDirectory = true;

			if (sfd.ShowDialog() == DialogResult.OK)
			{
				List<TrackInfo> playList = new List<TrackInfo>();
				foreach (ListViewItem item in m_lvPlaylist.Items)
				{
					TrackInfo t = item.Tag as TrackInfo;
					playList.Add(t);
				}

				PlaylistUtil.SavePlaylist(playList, sfd.FileName);
			}
		}

		/// <summary>
		/// Opens the screen for the user to configure settings for the application.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_miSettings_Click(object sender, EventArgs e)
		{
			FrmSettings frm = new FrmSettings();
			frm.MainForm = this;
			frm.ShowDialog();
		}

		/// <summary>
		/// Allows the user to select an MP3 file to open and play.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_miOpenMP3File_Click(object sender, EventArgs e)
		{
			OpenFileDialog ofd = new OpenFileDialog();
			ofd.Filter = "Music Files (*.mp3, *.wma, *.wav)|*.mp3;*.wma;*.wav|All Files (*.*)|*.*";
			ofd.Multiselect = true;
			ofd.RestoreDirectory = true;

			if (ofd.ShowDialog() == DialogResult.OK)
			{
				PerformDefaultFileOption(ofd.FileNames);
			}
		}

		/// <summary>
		/// For the given list of files, perform the default playlist option for them (either replace the playlist and start playing,
		/// add to the playlist and start playing, or add to the playlist and don't start playing).
		/// </summary>
		/// <param name="asFiles"></param>
		public void PerformDefaultFileOption(string[] asFiles)
		{
			PerformDefaultFileOption(asFiles, false);
		}

		public void PerformDefaultFileOption(string[] asFiles, bool bNeverAutoPlay)
		{
			if (asFiles.Length == 0)
			{
				return;
			}

			if (MediaUtil.Settings.DefaultFileAction == PlayerSettings.Actions.Replace)
			{
				m_lvPlaylist.Items.Clear();
			}

			ListViewItem item = AddFilesToPlaylist(asFiles, null);

			// Start it playing unless we are only supposed to enqueue and something is already playing
			if (!bNeverAutoPlay && item != null && !(MediaUtil.Settings.DefaultFileAction == PlayerSettings.Actions.Enqueue && this.CurrentPlayer.Media != null && this.CurrentPlayer.Media.IsPlaying))
			{
				this.CurrentPlayer.OpenMedia(item);
			}
		}

		/// <summary>
		/// Adds the given files to the playlist.  If lviAfter is specified, they will be added after that item
		/// in the playlist.  Otherwise they will be added at the end.
		/// </summary>
		/// <param name="asFiles"></param>
		/// <param name="lviAfter"></param>
		/// <returns></returns>
		public ListViewItem AddFilesToPlaylist(string[] asFiles, ListViewItem lviAfter)
		{
			ListViewItem item = null;
			List<ListViewItem> alvItems = new List<ListViewItem>();
			foreach (string sFile in asFiles)
			{
				// Look up the ID3 tag info to make the list view item
				TrackInfo t = MediaUtil.GetTrackInfoForFile(sFile);
				t.RefreshedFromFile = true;
				if (t.Error.Length > 0)
				{
					continue;
				}

				ListViewItem lvi = new ListViewItem(t.Artist);
				MediaUtil.RefreshPlaylistListViewItem(t, lvi);
				alvItems.Add(lvi);

				// Record the first item loaded to return
				if (item == null)
				{
					item = lvi;
				}
			}

			FrmLibraryMaint.PublishErrors();

			if (alvItems.Count > 0)
			{
				if (lviAfter != null)
				{
					int nDropPosition = lviAfter.Index;
					foreach (ListViewItem itemDragged in alvItems)
					{
						m_lvPlaylist.Items.Insert(nDropPosition, itemDragged);
						nDropPosition++;
					}
				}
				else
				{
					List<ListViewItem> items = new List<ListViewItem>();
					foreach (ListViewItem itemDragged in alvItems)
					{
						items.Add(itemDragged);
					}
					m_lvPlaylist.Items.AddRange(items.ToArray());
				}
			}

			// Reindex playlist
			OnPlaylistChanged(new EventArgs());

			return item;
		}

		/// <summary>
		/// Plays the next track when a player finishes playing its track.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void CurrentPlayer_FinishedTrack(object sender, EventArgs e)
		{
			if (this.HasNextSong)
			{
				// Play next track
				PnlPlayer player = sender as PnlPlayer;
				player.OpenMedia(this.NextSong);
			}
		}

		private void CurrentPlayer_Playing(object sender, EventArgs e)
		{
			SetTaskbarPlaying();
		}

		private void CurrentPlayer_Paused(object sender, EventArgs e)
		{
			SetTaskbarPaused();
		}

		private void CurrentPlayer_Stopped(object sender, EventArgs e)
		{
			SetTaskbarStopped();
		}

		/// <summary>
		/// Hidden item to help find duplicates.  If at least three different track titles
		/// in a row are there multiple times in a row, highlight the last of them.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lblResultsInfo_Click(object sender, EventArgs e)
		{
			if (m_lvLibrary.Items.Count == 0)
			{
				return;
			}

			int nStart = 0;
			ListView.SelectedIndexCollection sic = m_lvLibrary.SelectedIndices;
			if (sic.Count > 0)
			{
				// Start with the last highlighted record
				nStart = sic[sic.Count - 1];
			}

			List<string> asLastDuplicated = new List<string>();
			string sLastTitle = string.Empty;
			bool bLastWasNew = true;
			for (int i = nStart; i < m_lvLibrary.Items.Count; i++)
			{
				ListViewItem lvi = m_lvLibrary.Items[i];
				TrackInfo t = (TrackInfo)lvi.Tag;

				if (bLastWasNew && t.Title.ToUpper() != sLastTitle)
				{
					asLastDuplicated.Clear();
				}

				if (!asLastDuplicated.Contains(t.Title.ToUpper()))
				{
					if (t.Title.ToUpper() == sLastTitle)
					{
						asLastDuplicated.Add(t.Title.ToUpper());
						bLastWasNew = false;
					}
					else
					{
						sLastTitle = t.Title.ToUpper();
						bLastWasNew = true;
					}
				}

				if (asLastDuplicated.Count > 2)
				{
					// Found a run of at least 3 duplicated titles in a row, so highlight it and scroll to it
					m_lvLibrary.SelectedItems.Clear();
					m_lvLibrary.Items[i].Selected = true;
					m_lvLibrary.EnsureVisible(i);
					return;
				}
			}
		}

		#endregion Other Main Form Handlers

		#region Drag and Drop

		/// <summary>
		/// Allow the playlist items to be dragged.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lvPlaylist_ItemDrag(object sender, ItemDragEventArgs e)
		{
			DoDragDrop(e.Item, DragDropEffects.Move);
		}

		/// <summary>
		/// Allow the playlist to be dropped onto.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lvPlaylist_DragEnter(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(typeof(ListViewItem)))
			{
				// For some reason, Copy gives a circle with a slash through it here?
				//if (m_bDraggingFromLibrary)
				//{
				//    e.Effect = DragDropEffects.Copy;
				//}
				//else
				//{
				e.Effect = DragDropEffects.Move;
				//}
			}
			else if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				e.Effect = DragDropEffects.Copy;
			}
		}

		/// <summary>
		/// Handles dropping items on the playlist.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lvPlaylist_DragDrop(object sender, DragEventArgs e)
		{
			Point pnt = m_lvPlaylist.PointToClient(new Point(e.X, e.Y));
			ListViewItem item = m_lvPlaylist.GetItemAt(pnt.X, pnt.Y);

			if (e.Data.GetDataPresent(typeof(ListViewItem)))
			{
				// If we are dropping on an item, get its position instead of adding to the end
				int nDropPosition = -1;
				if (item != null)
				{
					nDropPosition = item.Index;
				}

				if (m_bDraggingFromLibrary)
				{
					// User dragged and dropped items from the library
					if (nDropPosition == -1)
					{
						// Add to end
						AddLibraryItemsToPlaylist(m_lvLibrary.SelectedItems);
					}
					else
					{
						// Add to dropped location
						foreach (ListViewItem lvi in m_lvLibrary.SelectedItems)
						{
							AddLibraryItemToPlaylist(lvi, nDropPosition);
							nDropPosition++;
						}
					}
				}
				else
				{
					// User is reorganizing items within the playlist
					foreach (ListViewItem lvi in m_lvPlaylist.SelectedItems)
					{
						if (nDropPosition == -1)
						{
							// Move to end
							ListViewItem lviNew = (ListViewItem)lvi.Clone();
							m_lvPlaylist.Items.Add(lviNew);
							if (this.CurrentPlayer.Current == lvi)
							{
								this.CurrentPlayer.Current = lviNew;
							}
						}
						else
						{
							// Move to dropped location
							ListViewItem lviNew = (ListViewItem)lvi.Clone();
							m_lvPlaylist.Items.Insert(nDropPosition, lviNew);
							nDropPosition++;
							if (this.CurrentPlayer.Current == lvi)
							{
								this.CurrentPlayer.Current = lviNew;
							}
						}
					}

					// Remove the old items
					foreach (ListViewItem lvi in m_lvPlaylist.SelectedItems)
					{
						m_lvPlaylist.Items.Remove(lvi);
					}
				}
			}
			else if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				string[] asFileDropped = (string[])e.Data.GetData(DataFormats.FileDrop);
				AddFilesToPlaylist(asFileDropped, item);
			}

			// Reindex playlist
			OnPlaylistChanged(new EventArgs());
		}

		/// <summary>
		/// Allow the library items to be dragged.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_lvLibrary_ItemDrag(object sender, ItemDragEventArgs e)
		{
			m_bDraggingFromLibrary = true;
			DoDragDrop(e.Item, DragDropEffects.Move);
			m_bDraggingFromLibrary = false;
		}

		#endregion Drag and Drop

		#region Form Loading/Closing

		/// <summary>
		/// Handles all initialization needed when the form opens, such as loading settings, reading command line options, and configuring things
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void FrmMain_Load(object sender, EventArgs e)
		{
			if (CLSID_TaskbarList == null)
			{
				CLSID_TaskbarList = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("56FDF344-FD6D-11D0-958A-006097C9A090"), true)) as ITaskbarList3;
			}

			this.Size = MediaUtil.Settings.DefaultFullSize;
			m_pnlPlaylist.Height = MediaUtil.Settings.PlaylistHeight;

			this.ShowInTaskbar = MediaUtil.Settings.ShowInTaskbar;

			if (MediaUtil.Settings.ShowInTray)
			{
				m_trayIcon.Icon = this.Icon;
				m_trayIcon.Visible = true;
			}

			this.CurrentPlayer.FinishedTrack += new EventHandler(CurrentPlayer_FinishedTrack);
			this.CurrentPlayer.Playing += new EventHandler(CurrentPlayer_Playing);
			this.CurrentPlayer.Paused += new EventHandler(CurrentPlayer_Paused);
			this.CurrentPlayer.Stopped += new EventHandler(CurrentPlayer_Stopped);

			// Register the play/pause hotkey (default is Ctrl-Alt-Shift-F8)
			if (MediaUtil.Settings.PlayPauseKey != Keys.None)
			{
				WindowsShell.RegisterHotKey(this, MediaUtil.Settings.PlayPauseKey);
			}

			m_pnlWindowShade = new PnlWindowShade(this);
			m_pnlWindowShade.Visible = false;
			this.Controls.Add(m_pnlWindowShade);

			if (MediaUtil.Settings.DefaultCompactLocation == new Point(-1, -1))
			{
				MediaUtil.Settings.DefaultCompactLocation = this.Location;
			}

			m_ptCompactLocation = MediaUtil.Settings.DefaultCompactLocation;
			m_ptFullLocation = this.Location;

			this.CurrentPlayer.Volume = MediaUtil.Settings.LastVolume;
			this.CurrentPlayer.Balance = MediaUtil.Settings.LastBalance;
			this.CurrentPlayer.Muted = MediaUtil.Settings.LastMuted;

			if (MediaUtil.Settings.RememberPlaylist && File.Exists(MediaUtil.Settings.DefaultPlaylistFile))
			{
				List<TrackInfo> playList = PlaylistUtil.LoadPlaylist(MediaUtil.Settings.DefaultPlaylistFile);

				// Load the default playlist
				List<ListViewItem> items = new List<ListViewItem>();
				foreach (TrackInfo t in playList)
				{
					ListViewItem lvi = MediaUtil.GetPlaylistListViewItem(t);

					items.Add(lvi);
				}
				m_lvPlaylist.Items.AddRange(items.ToArray());

				RefreshPlaylistAsync();

				OnPlaylistChanged(new EventArgs());

				// Jump to the point where it was last playing
				if (m_asArgs.Length == 0 && MediaUtil.Settings.LastPlayingIndex > -1 &&
					m_lvPlaylist.Items.Count > MediaUtil.Settings.LastPlayingIndex)
				{
					this.CurrentPlayer.OpenMedia(m_lvPlaylist.Items[MediaUtil.Settings.LastPlayingIndex], false);

					if (this.CurrentPlayer.Media != null)
					{
						this.CurrentPlayer.Media.Seek(MediaUtil.Settings.LastPlayingTime);
						this.CurrentPlayer.DisplayTrackTime(MediaUtil.Settings.LastPlayingTime);
					}
				}
			}

			// Set default column widths and visibilities
			foreach (ColumnHeader header in m_lvLibrary.Columns)
			{
				// Restore to last known width
				PlayerSettings.Column col = MediaUtil.Settings.GetSavedColumn(MediaUtil.Settings.LibraryColumns, PlayerSettings.DefaultLibraryColumns, header.Text, false);
				header.Width = col.Width;
				header.DisplayIndex = col.DisplayIndex;
			}
			foreach (ColumnHeader header in m_lvPlaylist.Columns)
			{
				// Restore to last known width
				PlayerSettings.Column col = MediaUtil.Settings.GetSavedColumn(MediaUtil.Settings.PlaylistColumns, PlayerSettings.DefaultPlaylistColumns, header.Text, false);
				header.Width = col.Width;
				header.DisplayIndex = col.DisplayIndex;
			}

			if (MediaUtil.Settings.CompactMode)
			{
				m_btnCompact_Click(null, null);
			}

			HandleCommandLineParameters(m_asArgs);
		}

		private void HandleCommandLineParameters(string[] asArgs)
		{
			if (asArgs.Length > 0)
			{
				List<string> lsArgs = new List<string>();
				lsArgs.AddRange(asArgs);
				bool bEnqueue = false;
				if (lsArgs.Contains("-enqueue"))
				{
					bEnqueue = true;
					lsArgs.Remove("-enqueue");
					asArgs = lsArgs.ToArray();
				}

				PerformDefaultFileOption(asArgs, bEnqueue);
			}
		}

		/// <summary>
		/// Starts a new thread to refresh the playlist in the background,
		/// if the user wants to refresh the playlist upon load.
		/// </summary>
		private void RefreshPlaylistAsync()
		{
			try
			{
				if (MediaUtil.Settings.RefreshLoadingPlaylist)
				{
					// Start a new thread to refresh the playlist
					Form.CheckForIllegalCrossThreadCalls = false;
					BackgroundWorker bw = new BackgroundWorker();
					bw.DoWork += new DoWorkEventHandler(
						delegate(object o, DoWorkEventArgs args)
						{
							foreach (ListViewItem item in m_lvPlaylist.Items)
							{
								TrackInfo t = item.Tag as TrackInfo;
								string sHash = t.Hash;
								t = MediaUtil.GetTrackInfoForFile(t.File);
								if (t.Hash.Length == 0 && sHash.Length > 0)
								{
									// Hash is lost in the call to GetTrackInfoForFile, so restore it if we had one before
									t.Hash = sHash;
								}
								if (t.Error.Length > 0)
								{
									continue;
								}

								MediaUtil.RefreshPlaylistListViewItem(t, item);

								if (item == this.CurrentPlayer.Current)
								{
									this.CurrentPlayer.Current.Font = new Font(this.CurrentPlayer.Current.Font.FontFamily, this.CurrentPlayer.Current.Font.Size, FontStyle.Bold);
								}
							}

							FrmLibraryMaint.PublishErrors();
						});
					bw.RunWorkerAsync();
				}
			}
			catch (Exception ex)
			{
				// Ignore any exceptions
				System.Diagnostics.Debug.WriteLine("Problem with thread refreshing playlist: " + ex.ToString());
				return;
			}
		}

		/// <summary>
		/// Handles all cleanup needed when the form closes, such as saving settings and unregistering the listener for the global play/pause hotkey.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (FrmLibraryMaint.ProgressCurrent != FrmLibraryMaint.ProgressMaximum)
			{
				DialogResult dr = MessageBox.Show("The library is currently loading data.  Quitting will stop this.  Are you sure you want to quit?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (dr == DialogResult.No)
				{
					e.Cancel = true;
					return;
				}
			}

			WindowsShell.UnregisterHotKey(this);

			if (m_pnlMain.Visible)
			{
				// Haven't saved window size yet, so do it now
				MediaUtil.Settings.DefaultFullSize = this.Size;
				MediaUtil.Settings.PlaylistHeight = m_pnlPlaylist.Height;
			}

			if (this.CurrentPlayer.Current != null)
			{
				MediaUtil.Settings.LastPlayingIndex = m_lvPlaylist.Items.IndexOf(this.CurrentPlayer.Current);
			}

			if (this.CurrentPlayer.Media != null)
			{
				MediaUtil.Settings.LastPlayingTime = this.CurrentPlayer.Media.GetCurrentPosition();
			}

			MediaUtil.Settings.LastVolume = this.CurrentPlayer.Volume;
			MediaUtil.Settings.LastBalance = this.CurrentPlayer.Balance;
			MediaUtil.Settings.LastMuted = this.CurrentPlayer.Muted;

			// Save last column widths
			foreach (ColumnHeader header in m_lvLibrary.Columns)
			{
				MediaUtil.Settings.SetSavedColumn(MediaUtil.Settings.LibraryColumns, header);
			}
			foreach (ColumnHeader header in m_lvPlaylist.Columns)
			{
				MediaUtil.Settings.SetSavedColumn(MediaUtil.Settings.PlaylistColumns, header);
			}

			// If the window has been shrunken to the compact size, we are in compact mode
			MediaUtil.Settings.CompactMode = this.Size == MediaUtil.Settings.DefaultCompactSize;

			try
			{
				MediaUtil.Settings.SaveSettings();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error saving settings:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

			if (MediaUtil.Settings.RememberPlaylist)
			{
				List<TrackInfo> playList = new List<TrackInfo>();
				foreach (ListViewItem item in m_lvPlaylist.Items)
				{
					TrackInfo t = item.Tag as TrackInfo;
					playList.Add(t);
				}

				try
				{
					PlaylistUtil.SavePlaylist(playList, MediaUtil.Settings.DefaultPlaylistFile);
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error saving playlist:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		/// <summary>
		/// Bring this form to the foreground by making it Always On Top and then restore the previous value of that setting.
		/// </summary>
		private void ShowThisWindow()
		{
			if (this.WindowState == FormWindowState.Minimized)
			{
				this.WindowState = FormWindowState.Normal;
			}

			bool bTop = this.TopMost;
			this.TopMost = true;
			this.TopMost = bTop;
		}

		#endregion Form Loading/Closing

		#endregion Event Handlers

	}
}