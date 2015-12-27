using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SQLite;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using System.IO;

namespace MP3Player
{
	public class MediaUtil
	{
		private static PlayerSettings m_settings = new PlayerSettings();

		public static PlayerSettings Settings
		{
			get { return m_settings; }
			set { m_settings = value; }
		}

		/// <summary>
		/// Gets basic ID3 tag metadata about the specified file.
		/// </summary>
		/// <param name="sFile"></param>
		/// <returns></returns>
		public static TrackInfo GetTrackInfoForFile(string sFile)
		{
			return GetTrackInfoForFile(sFile, false);
		}

		/// <summary>
		/// Gets either just basic or both basic and extended ID3 tag metadata about the specified file.
		/// </summary>
		/// <param name="sFile"></param>
		/// <param name="bExtendedInfo"></param>
		/// <returns></returns>
		public static TrackInfo GetTrackInfoForFile(string sFile, bool bExtendedInfo)
		{
			return GetTrackInfoForFile(sFile, bExtendedInfo, false);
		}

		/// <summary>
		/// Gets either just basic or both basic and extended ID3 tag metadata about the specified file.
		/// </summary>
		/// <param name="sFile"></param>
		/// <param name="bExtendedInfo"></param>
		/// <param name="bGetHash"></param>
		/// <returns></returns>
		public static TrackInfo GetTrackInfoForFile(string sFile, bool bExtendedInfo, bool bGetHash)
		{
			TrackInfo t = new TrackInfo();

			TagLib.File file = null;

			try
			{
				file = TagLib.File.Create(sFile);
			}
			catch (Exception ex)
			{
				string sError = "Error with " + sFile + ": " + ex.Message;
				MediaLibrary.Errors.Add(sError);
				t.Error = sError;
				return t;
			}

			t.File = sFile;

			t.Title = string.Empty;
			if (file.Tag.Title != null)
			{
				t.Title = file.Tag.Title;
			}

			t.Artist = string.Empty;
			if (file.Tag.JoinedPerformers != null)
			{
				t.Artist = file.Tag.JoinedPerformers;
			}

			t.Album = string.Empty;
			if (file.Tag.Album != null)
			{
				t.Album = file.Tag.Album;
			}

			t.TrackNo = null;
			if (file.Tag.Track > 0)
			{
				t.TrackNo = (int)file.Tag.Track;
			}

			t.TrackCount = null;
			if (file.Tag.TrackCount > 0)
			{
				t.TrackCount = (int)file.Tag.TrackCount;
			}

			t.Track = string.Empty;
			if (t.TrackNo != null && t.TrackNo > 0)
			{
				t.Track = t.TrackNo.ToString();

				if (t.TrackCount != null && t.TrackCount > 0)
				{
					t.Track += "/" + t.TrackCount.ToString();
				}
			}

			t.Genre = string.Empty;
			if (file.Tag.Genres != null && file.Tag.Genres.Length > 0)
			{
				t.Genre = file.Tag.Genres[0];
			}

			t.Year = null;
			if (file.Tag.Year > 0)
			{
				t.Year = (int)file.Tag.Year;
			}

			// Get the CBR bitrate
			t.BitRate = file.Properties.AudioBitrate;

			t.Duration = null;
			if (file.Properties.Duration != null)
			{
				t.Duration = (int)file.Properties.Duration.TotalMilliseconds;
			}

			// See if we have a special tag with a more accurate VBR bitrate
			foreach (TagLib.ICodec codec in file.Properties.Codecs)
			{
				if (codec is TagLib.Mpeg.AudioHeader && t.Duration.HasValue && t.Duration > 0)
				{
					TagLib.Mpeg.AudioHeader header = (TagLib.Mpeg.AudioHeader)codec;
					if (header.XingHeader.Present)
					{
						// Multiply by 8 to get bits, divide by length in milliseconds to get kilobits per second
						t.BitRate = Convert.ToInt32(header.XingHeader.TotalSize * 8 / t.Duration);
						t.IsVBR = true;
					}
					else if (header.VBRIHeader.Present)
					{
						// Multiply by 8 to get bits, divide by length in milliseconds to get kilobits per second
						t.BitRate = Convert.ToInt32(header.VBRIHeader.TotalSize * 8 / t.Duration);
						t.IsVBR = true;
					}
				}
			}

			t.Channels = file.Properties.AudioChannels;
			t.SampleRate = file.Properties.AudioSampleRate;
			t.AudioStartOffset = file.InvariantStartPosition;
			t.AudioEndOffset = file.InvariantEndPosition;

			if (bExtendedInfo)
			{
				if (file.Tag.Pictures.Length > 0)
				{
					TagLib.IPicture pict = file.Tag.Pictures[0];
					MemoryStream stream = new MemoryStream(pict.Data.Data);
					if (stream.Length > 0)
					{
						t.AlbumArt = Image.FromStream(stream);
					}
				}

				t.AlbumArtist = string.Empty;
				if (file.Tag.JoinedAlbumArtists != null)
				{
					t.AlbumArtist = file.Tag.JoinedAlbumArtists;
				}

				t.Performer = string.Empty;
				if (file.Tag.JoinedPerformers != null)
				{
					t.Performer = file.Tag.JoinedPerformers;
				}

				t.Comments = string.Empty;
				if (file.Tag.Comment != null)
				{
					t.Comments = file.Tag.Comment;
				}

				t.CodecDescription = string.Empty;
				if (file.Properties.Description != null)
				{
					t.CodecDescription = file.Properties.Description;
				}

				t.Timestamp = File.GetLastWriteTime(t.File);
				t.Size = new FileInfo(t.File).Length;
			}

			if (bGetHash)
			{
				int nSize = (int)(t.AudioEndOffset - t.AudioStartOffset);
				try
				{
					using (FileStream fs = new FileStream(sFile, FileMode.Open, FileAccess.Read))
					{
						byte[] buffer = new byte[nSize];
						fs.Seek(t.AudioStartOffset, SeekOrigin.Begin);
						fs.Read(buffer, 0, nSize);
						using (System.Security.Cryptography.SHA1CryptoServiceProvider sha = new System.Security.Cryptography.SHA1CryptoServiceProvider())
						{
							//string sHash = Convert.ToBase64String(buffer);
							t.Hash = BitConverter.ToString(sha.ComputeHash(buffer)).Replace("-", "");
						}
					}
				}
				catch (Exception ex)
				{
					string sError = "Error: " + ex.Message + "\r\n" + ex.StackTrace;
					System.Diagnostics.Debug.WriteLine(sError);
					t.Error = sError;
				}
			}

			t.RefreshedFromFile = true;

			return t;
		}

		public static Image GetImageForFile(string sFile)
		{
			TagLib.File file = null;
			Image img = null;

			try
			{
				file = TagLib.File.Create(sFile);

				if (file.Tag.Pictures.Length > 0)
				{
					TagLib.IPicture pict = file.Tag.Pictures[0];
					MemoryStream stream = new MemoryStream(pict.Data.Data);
					img = Image.FromStream(stream);
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine("Error with " + sFile + ": " + ex.Message);
			}

			return img;
		}

		/// <summary>
		/// Shrinks an image to fit within the specified dimensions.
		/// </summary>
		/// <param name="img"></param>
		/// <param name="nWidth"></param>
		/// <param name="nHeight"></param>
		/// <returns></returns>
		public static Image ShrinkToFit(Image img, int nWidth, int nHeight)
		{
			double dWidthRatio = (double)nWidth / img.Width;
			double dHeightRatio = (double)nHeight / img.Height;
			double dMinRatio = Math.Min(dWidthRatio, dHeightRatio);

			if (dMinRatio < 1)
			{
				int nNewWidth = (int)(dMinRatio * img.Width);
				if (nNewWidth < 1)
				{
					nNewWidth = 1;
				}
				int nNewHeight = (int)(dMinRatio * img.Height);
				if (nNewHeight < 1)
				{
					nNewHeight = 1;
				}
				Image imgResized = new Bitmap(nNewWidth, nNewHeight);
				Graphics.FromImage(imgResized).DrawImage(img, 0, 0, nNewWidth, nNewHeight);
				return imgResized;
			}
			else
			{
				return img;
			}
		}

		/// <summary>
		/// Converts a number of milliseconds to a time.
		/// </summary>
		/// <param name="nMS"></param>
		/// <returns></returns>
		public static string MSToTime(int nMS)
		{
			return MSToTime(nMS, false);
		}

		/// <summary>
		/// Converts a number of milliseconds to a time.
		/// </summary>
		/// <param name="nMS"></param>
		/// <returns></returns>
		public static string MSToTime(int nMS, bool bLong)
		{
			double dSec = nMS / 1000.0;
			double dMin = dSec / 60.0;
			double dHour = dMin / 60.0;
			dSec = dSec % 60;

			if (bLong)
			{
				dMin = dMin % 60;
				return Math.Floor(dHour).ToString("00") + ":" +  Math.Floor(dMin).ToString("00") + ":" + dSec.ToString("00.000");
			}
			else
			{
				if ((int)Math.Round(dSec) == 60)
				{
					dSec = 0;
					dMin++;
				}
				return  Math.Floor(dMin).ToString("0") + ":" + dSec.ToString("00");
			}
		}

		/// <summary>
		/// Converts a number of milliseconds to a time in days.
		/// </summary>
		/// <param name="nMS"></param>
		/// <returns></returns>
		public static string MSToTimeDays(long nMS)
		{
			double dSec = Math.Round(nMS / 1000.0);
			double dMin = dSec / 60.0;
			double dHour = dMin / 60.0;
			double dDay = dHour / 24.0;
			dSec = Math.Floor(dSec % 60);
			dMin = Math.Floor(dMin % 60);
			dHour = Math.Floor(dHour % 24);
			dDay = Math.Floor(dDay);

			return (dDay > 0 ? dDay > 1 ? dDay + " days, " : "1 day, " : "") + (dHour > 0 ? dHour.ToString("0") + ":" : "") + dMin.ToString(dDay > 0 || dHour > 0 ? "00" : "0") + ":" + dSec.ToString("00");
		}

		/// <summary>
		/// Based on the information in the passed TrackInfo object, generates a new playlist list view item for it.
		/// </summary>
		/// <param name="t"></param>
		public static ListViewItem GetPlaylistListViewItem(TrackInfo t)
		{
			ListViewItem lvi = new ListViewItem();
			RefreshPlaylistListViewItem(t, lvi);

			lvi.Tag = t;

			return lvi;
		}

		/// <summary>
		/// Based on the information in the passed TrackInfo object, refreshes the passed playlist list view item.
		/// </summary>
		/// <param name="t"></param>
		public static void RefreshPlaylistListViewItem(TrackInfo t, ListViewItem lvi)
		{
			string sDuration = string.Empty;
			if (t.Duration.HasValue)
			{
				sDuration = MediaUtil.MSToTime(t.Duration.Value);
			}

			// Need to back up Text and Font since it is wiped out by Clear
			string sText = lvi.Text;
			lvi.SubItems.Clear();
			lvi.Text = sText;
			lvi.SubItems.Add(t.Artist);
			lvi.SubItems.Add(t.Album);
			lvi.SubItems.Add(t.Title);
			lvi.SubItems.Add(t.Track);
			lvi.SubItems.Add(Convert.ToString(t.Year));
			lvi.SubItems.Add(Convert.ToString(t.BitRate));
			lvi.SubItems.Add(sDuration);
			lvi.SubItems.Add(t.File);

			lvi.Tag = t;
		}

		/// <summary>
		/// Based on the information in the passed TrackInfo object, generates a new library list view item for it.
		/// </summary>
		/// <param name="t"></param>
		public static ListViewItem GetLibraryListViewItem(TrackInfo t)
		{
			ListViewItem lvi = new ListViewItem();
			RefreshLibraryListViewItem(t, lvi);

			lvi.Tag = t;

			return lvi;
		}

		/// <summary>
		/// Based on the information in the passed TrackInfo object, refreshes the passed library list view item.
		/// </summary>
		/// <param name="t"></param>
		public static void RefreshLibraryListViewItem(TrackInfo t, ListViewItem lvi)
		{
			string sDuration = string.Empty;
			if (t.Duration.HasValue)
			{
				sDuration = MediaUtil.MSToTime(t.Duration.Value);
			}

			lvi.SubItems.Clear();
			lvi.Text = t.Artist;
			lvi.SubItems.Add(t.Album);
			lvi.SubItems.Add(t.Title);
			lvi.SubItems.Add(t.Track);
			lvi.SubItems.Add(Convert.ToString(t.Year));
			lvi.SubItems.Add(Convert.ToString(t.BitRate));
			lvi.SubItems.Add(sDuration);
			lvi.SubItems.Add(t.File);

			lvi.Tag = t;

			if (t.Flagged)
			{
				lvi.ForeColor = Color.Blue;
			}
		}

		/// <summary>
		/// Writes any changed ID3 tag values to the file.
		/// </summary>
		/// <param name="t"></param>
		public static bool UpdateTrackInfoToFile(TrackInfo t)
		{
			TagLib.File file = null;
			bool bHasChanges = false;
			TagLib.Id3v2.Tag.UseNumericGenres = false;

			try
			{
				file = TagLib.File.Create(t.File);
			}
			catch (Exception ex)
			{
				MediaLibrary.Errors.Add("Error with " + t.File + ": " + ex.Message);
				return false;
			}

			if (file.Tag.Title != t.Title)
			{
				file.Tag.Title = t.Title;
				bHasChanges = true;
			}

			if (file.Tag.Performers.Length == 1 && t.Artist.Length == 0)
			{
				file.Tag.Performers = new string[0];
				bHasChanges = true;
			}
			else if ((file.Tag.Performers.Length == 0 && t.Artist.Length > 0) ||
				(file.Tag.Performers.Length > 0 && file.Tag.Performers[0] != t.Artist))
			{
				// Note that if there is more than one performer, all others will be lost
				file.Tag.Performers = new string[] { t.Artist };
				bHasChanges = true;
			}

			if (file.Tag.Album != t.Album)
			{
				file.Tag.Album = t.Album;
				bHasChanges = true;
			}

			if (!(file.Tag.Track == 0 && t.TrackNo == null) && file.Tag.Track != (uint)t.TrackNo)
			{
				file.Tag.Track = (uint)t.TrackNo;
				bHasChanges = true;
			}

			if (!(file.Tag.TrackCount == 0 && t.TrackCount == null) && file.Tag.TrackCount != (uint)t.TrackCount)
			{
				file.Tag.TrackCount = (uint)t.TrackCount;
				bHasChanges = true;
			}

			if (file.Tag.Genres.Length == 1 && t.Genre.Length == 0)
			{
				file.Tag.Genres = new string[0];
				bHasChanges = true;
			}
			else if (file.Tag.Genres.Length == 0 && t.Genre.Length > 0)
			{
				file.Tag.Genres = new string[] { t.Genre };
				bHasChanges = true;
			}
			else if (file.Tag.Genres.Length > 0 && file.Tag.Genres[0] != t.Genre)
			{
				file.Tag.Genres[0] = t.Genre;
				bHasChanges = true;
			}

			if (!(file.Tag.Year == 0 && t.Year == null) && file.Tag.Year != (uint)t.Year)
			{
				file.Tag.Year = (uint)t.Year;
				bHasChanges = true;
			}

			if (file.Tag.AlbumArtists.Length == 1 && t.AlbumArtist.Length == 0)
			{
				file.Tag.AlbumArtists = new string[0];
				bHasChanges = true;
			}
			else if ((file.Tag.AlbumArtists.Length == 0 && t.AlbumArtist.Length > 0) ||
				(file.Tag.AlbumArtists.Length > 0 && file.Tag.AlbumArtists[0] != t.AlbumArtist))
			{
				// Note that if there is more than one album artist, all others will be lost
				file.Tag.AlbumArtists = new string[] { t.AlbumArtist };
				bHasChanges = true;
			}

			if (file.Tag.Performers.Length == 1 && t.Performer.Length == 0)
			{
				file.Tag.Performers = new string[0];
				bHasChanges = true;
			}
			else if ((file.Tag.Performers.Length == 0 && t.Performer.Length > 0) ||
				(file.Tag.Performers.Length > 0 && file.Tag.Performers[0] != t.Performer))
			{
				// Note that if there is more than one performer, all others will be lost
				file.Tag.Performers = new string[] { t.Performer };
				bHasChanges = true;
			}

			if (file.Tag.Comment != t.Comments)
			{
				file.Tag.Comment = t.Comments;
				bHasChanges = true;
			}

			// TODO: Allow changing album art

			if (bHasChanges)
			{
				try
				{
					file.Save();
				}
				catch (Exception ex)
				{
					MediaLibrary.Errors.Add("Could not save tag data.  Make sure the file isn't open elsewhere.  Technical details:\r\n" + ex.Message);
					return false;
				}
			}

			if (MediaUtil.Settings.RetainTimestamp)
			{
				// Restore original timestamp
				File.SetLastWriteTime(t.File, t.Timestamp);
			}
			else
			{
				t.Timestamp = File.GetLastWriteTime(t.File);
			}

			return true;
		}
	}
}
