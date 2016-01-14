using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace MP3Player
{
	public class PlaylistUtil
	{

		/// <summary>
		/// Returns the contents of the given playlist file, reading M3U8 format.
		/// </summary>
		/// <param name="sPlaylistFile"></param>
		/// <returns></returns>
		public static List<TrackInfo> LoadPlaylist(string sPlaylistFile)
		{
			Directory.SetCurrentDirectory(Program.WorkingDirectory);
			List<TrackInfo> playList = new List<TrackInfo>();

			string sLastExtInf = string.Empty;
			string sLastHash = string.Empty;
			using (StreamReader reader = new StreamReader(sPlaylistFile))
			{
				string sLine;
				while ((sLine = reader.ReadLine()) != null)
				{
					if (sLine.StartsWith("#EXTINF"))
					{
						sLastExtInf = sLine;
					}
					else if (sLine.StartsWith("#HASH"))
					{
						sLastHash = sLine;
					}
					else if (sLine.StartsWith("#EXTM3U"))
					{
						// Do nothing -- first line of playlist file
					}
					else
					{
						if (!File.Exists(sLine))
						{
							// If hash exists in playlist but file is invalid, try to find replacement file
							if (sLastHash.Length > 0)
							{
								sLine = MediaLibrary.FindValidFileForHash(sLastHash.Substring(sLastHash.IndexOf(':') + 1));
							}
						}

						if (File.Exists(sLine))
						{
							string sFile = Path.GetFullPath(sLine);
							TrackInfo t = new TrackInfo();
							t.File = sFile;

							if (sLastExtInf.IndexOf(':') > 0)
							{
								sLastExtInf = sLastExtInf.Substring(sLastExtInf.IndexOf(':') + 1);
								int nSplit = sLastExtInf.IndexOf(',');
								if (nSplit > 0)
								{
									string sDuration = sLastExtInf.Substring(0, nSplit);
									int nDuration;
									if (Int32.TryParse(sDuration, out nDuration))
									{
										t.Duration = nDuration * 1000;
									}
									sLastExtInf = sLastExtInf.Substring(nSplit + 1);
								}

								nSplit = sLastExtInf.IndexOf(" - ");
								if (nSplit > 0)
								{
									t.Artist = sLastExtInf.Substring(0, nSplit);
									t.Title = sLastExtInf.Substring(nSplit + 3);
								}
							}

							if (sLastHash.IndexOf(':') > 0)
							{
								sLastHash = sLastHash.Substring(sLastHash.IndexOf(':') + 1);
								t.Hash = sLastHash;
							}

							playList.Add(t);
						}

						sLastExtInf = string.Empty;
						sLastHash = string.Empty;
					}
				}
			}

			return playList;
		}

		/// <summary>
		/// Saves the given playlist to the specified file, in M3U8 format.
		/// </summary>
		/// <param name="playList"></param>
		/// <param name="sPlaylistFile"></param>
		public static void SavePlaylist(List<TrackInfo> playList, string sPlaylistFile)
		{
			Directory.SetCurrentDirectory(Program.WorkingDirectory);
			using (StreamWriter writer = new StreamWriter(sPlaylistFile))
			{
				writer.WriteLine("#EXTM3U");

				foreach (TrackInfo t in playList)
				{
					if (t.Hash.Length > 0)
					{
						writer.WriteLine("#HASH:" + t.Hash);
					}
					writer.WriteLine("#EXTINF:" + (t.Duration / 1000) + "," + t.Artist + " - " + t.Title);
					writer.WriteLine(t.File);
				}
			}
		}
	}
}
