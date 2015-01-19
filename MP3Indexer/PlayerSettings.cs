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

		private bool m_bAlwaysOnTopCompact = false;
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

		private string m_sDefaultLibraryAction = string.Empty;
		public string DefaultLibraryAction
		{
			get { return m_sDefaultLibraryAction; }
			set { m_sDefaultLibraryAction = value; }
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

		private Size m_szDefaultCompactSize = new Size(436, 20);
		public Size DefaultCompactSize
		{
			get { return m_szDefaultCompactSize; }
			set { m_szDefaultCompactSize = value; }
		}

		/// <summary>
		/// Saves configuration settings to the file config.xml.
		/// </summary>
		public void SaveSettings()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(PlayerSettings));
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
