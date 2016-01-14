using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Xml.Serialization;
using System.IO;

namespace MP3Player
{
	public class PlayerSettings
	{

		private bool m_bSingleInstance = false;
		public bool SingleInstance
		{
			get { return m_bSingleInstance; }
			set { m_bSingleInstance = value; }
		}

		private bool m_bAlwaysOnTopCompact = true;
		public bool AlwaysOnTopCompact
		{
			get { return m_bAlwaysOnTopCompact; }
			set { m_bAlwaysOnTopCompact = value; }
		}

		private bool m_bRefreshLoadingPlaylist = false;
		public bool RefreshLoadingPlaylist
		{
			get { return m_bRefreshLoadingPlaylist; }
			set { m_bRefreshLoadingPlaylist = value; }
		}

		private bool m_bRefreshPlaylistAdd = false;
		public bool RefreshPlaylistAdd
		{
			get { return m_bRefreshPlaylistAdd; }
			set { m_bRefreshPlaylistAdd = value; }
		}

		private bool m_bShowInTaskbar = true;
		public bool ShowInTaskbar
		{
			get { return m_bShowInTaskbar; }
			set { m_bShowInTaskbar = value; }
		}

		private bool m_bShowInTray = false;
		public bool ShowInTray
		{
			get { return m_bShowInTray; }
			set { m_bShowInTray = value; }
		}

		private bool m_bRememberPlaylist = false;
		public bool RememberPlaylist
		{
			get { return m_bRememberPlaylist; }
			set { m_bRememberPlaylist = value; }
		}

		private bool m_bSmoothPlayPause = true;
		public bool SmoothPlayPause
		{
			get { return m_bSmoothPlayPause; }
			set { m_bSmoothPlayPause = value; }
		}

		private bool m_bTrackPlayCounts = true;
		public bool TrackPlayCounts
		{
			get { return m_bTrackPlayCounts; }
			set { m_bTrackPlayCounts = value; }
		}

		private int m_nTrackPlayCountsPercent = 20;
		public int TrackPlayCountsPercent
		{
			get { return m_nTrackPlayCountsPercent; }
			set { m_nTrackPlayCountsPercent = value; }
		}

		private bool m_bRetainTimestamp = true;
		public bool RetainTimestamp
		{
			get { return m_bRetainTimestamp; }
			set { m_bRetainTimestamp = value; }
		}

		private bool m_bIgnoreTheSort = true;
		public bool IgnoreTheSort
		{
			get { return m_bIgnoreTheSort; }
			set { m_bIgnoreTheSort = value; }
		}

		private bool m_bShowPlaylistIndexInCompactMode = false;
		public bool ShowPlaylistIndexInCompactMode
		{
			get { return m_bShowPlaylistIndexInCompactMode; }
			set { m_bShowPlaylistIndexInCompactMode = value; }
		}

		private bool m_bShowToastNotifications = true;
		public bool ShowToastNotifications
		{
			get { return m_bShowToastNotifications; }
			set { m_bShowToastNotifications = value; }
		}

		private int m_nToastSize = 200;
		public int ToastSize
		{
			get { return m_nToastSize; }
			set { m_nToastSize = value; }
		}

		private int m_nToastDuration = 5;
		public int ToastDuration
		{
			get { return m_nToastDuration; }
			set { m_nToastDuration = value; }
		}

		private string m_sToastScreen = PlayerSettings.Screens.Current;
		public string ToastScreen
		{
			get { return m_sToastScreen; }
			set { m_sToastScreen = value; }
		}

		private string m_sToastLocation = PlayerSettings.Corners.LowerRight;
		public string ToastLocation
		{
			get { return m_sToastLocation; }
			set { m_sToastLocation = value; }
		}

		private string m_sDefaultLibraryAction = PlayerSettings.Actions.Enqueue;
		public string DefaultLibraryAction
		{
			get { return m_sDefaultLibraryAction; }
			set { m_sDefaultLibraryAction = value; }
		}

		private string m_sDefaultFileAction = PlayerSettings.Actions.Play;
		public string DefaultFileAction
		{
			get { return m_sDefaultFileAction; }
			set { m_sDefaultFileAction = value; }
		}

		private int m_nLastPlayingIndex = 0;
		public int LastPlayingIndex
		{
			get { return m_nLastPlayingIndex; }
			set { m_nLastPlayingIndex = value; }
		}

		private int m_nLastPlayingTime = 0;
		public int LastPlayingTime
		{
			get { return m_nLastPlayingTime; }
			set { m_nLastPlayingTime = value; }
		}

		private int m_nLastVolume = 1000;
		public int LastVolume
		{
			get { return m_nLastVolume; }
			set { m_nLastVolume = value; }
		}

		private int m_nLastBalance = 500;
		public int LastBalance
		{
			get { return m_nLastBalance; }
			set { m_nLastBalance = value; }
		}

		private bool m_bLastMuted = false;
		public bool LastMuted
		{
			get { return m_bLastMuted; }
			set { m_bLastMuted = value; }
		}

		private string m_sDefaultPlaylistFile = "playlist.m3u8";
		public string DefaultPlaylistFile
		{
			get { return m_sDefaultPlaylistFile; }
			set { m_sDefaultPlaylistFile = value; }
		}

		private Size m_szDefaultFullSize = new Size(1280, 768);
		public Size DefaultFullSize
		{
			get { return m_szDefaultFullSize; }
			set { m_szDefaultFullSize = value; }
		}

		private int m_nPlaylistHeight = 200;
		public int PlaylistHeight
		{
			get { return m_nPlaylistHeight; }
			set { m_nPlaylistHeight = value; }
		}

		private Size m_szDefaultCompactSize = new Size(436, 20);
		public Size DefaultCompactSize
		{
			get { return m_szDefaultCompactSize; }
			set { m_szDefaultCompactSize = value; }
		}

		private Point m_ptDefaultCompactLocation = new Point(-1, -1);
		public Point DefaultCompactLocation
		{
			get { return m_ptDefaultCompactLocation; }
			set { m_ptDefaultCompactLocation = value; }
		}

		private Size m_szDefaultMetadataSize = new Size(632, 360);
		public Size DefaultMetadataSize
		{
			get { return m_szDefaultMetadataSize; }
			set { m_szDefaultMetadataSize = value; }
		}

		private bool m_bCompactMode = false;
		public bool CompactMode
		{
			get { return m_bCompactMode; }
			set { m_bCompactMode = value; }
		}

		public static class Actions
		{
			public const string Replace = "replace";
			public const string Play = "play";
			public const string Enqueue = "enqueue";
		}

		public static class Screens
		{
			public const string Current = "current";
			public const string Primary = "primary";
			public const string Any = "any";
		}

		public static class Corners
		{
			public const string UpperLeft = "upper-left";
			public const string UpperRight = "upper-right";
			public const string LowerLeft = "lower-left";
			public const string LowerRight = "lower-right";
		}

		/// <summary>
		/// Saves configuration settings to the file config.xml.
		/// </summary>
		public void SaveSettings()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(PlayerSettings));
			Directory.SetCurrentDirectory(Program.WorkingDirectory);
			using (TextWriter writer = new StreamWriter("config.xml"))
			{
				serializer.Serialize(writer, this);
			}
		}

		/// <summary>
		/// Loads configuration settings from the file config.xml.
		/// </summary>
		public void LoadSettings()
		{
			Directory.SetCurrentDirectory(Program.WorkingDirectory);
			if (File.Exists("config.xml"))
			{
				XmlSerializer deserializer = new XmlSerializer(typeof(PlayerSettings));
				using (TextReader reader = new StreamReader("config.xml"))
				{
					object obj = deserializer.Deserialize(reader);
					PlayerSettings settings = (PlayerSettings)obj;
					MediaUtil.Settings = settings;
				}
			}
		}

	}
}
