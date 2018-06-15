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

				// Access tags that TagLib doesn't normally support
				TagLib.Id3v2.Tag tagRaw = (TagLib.Id3v2.Tag)file.GetTag(TagLib.TagTypes.Id3v2);
				IEnumerable<TagLib.Id3v2.Frame> frames = tagRaw.GetFrames();

				foreach (TagLib.Id3v2.Frame frame in frames)
				{
					string sFrameID = frame.FrameId.ToString();
					switch (sFrameID)
					{
						case "TOPE":
							t.OriginalArtist = frame.ToString();
							break;
						case "TPUB":
							t.Publisher = frame.ToString();
							break;
						case "TENC":
							t.EncodedBy = frame.ToString();
							break;
					}
				}

				foreach (TagLib.ICodec codec in file.Properties.Codecs)
				{
					if (codec is TagLib.Mpeg.AudioHeader)
					{
						TagLib.Mpeg.AudioHeader hdr = (TagLib.Mpeg.AudioHeader)codec;
						if (hdr.XingHeader.Present)
						{
							// Has a Xing header, so read the codec information
							using (FileStream fs = new FileStream(sFile, FileMode.Open, FileAccess.Read))
							{
								int nSize = 160;
								int nXingOffset = TagLib.Mpeg.XingHeader.XingHeaderOffset(hdr.Version, hdr.ChannelMode);
								byte[] buffer = new byte[nSize];
								fs.Seek(file.InvariantStartPosition + nXingOffset, SeekOrigin.Begin);
								fs.Read(buffer, 0, nSize);

								int nXingFlags = buffer[7];
								bool bFrames = (nXingFlags & 1) != 0;
								bool bBytes = (nXingFlags & 2) != 0;
								bool bTOC = (nXingFlags & 4) != 0;
								bool bQuality = (nXingFlags & 8) != 0;

								int nLameOffset = 8 + (bFrames ? 4 : 0) + (bBytes ? 4 : 0) + (bTOC ? 100 : 0) + (bQuality ? 4 : 0);
								string sString = System.Text.Encoding.UTF8.GetString(buffer);
								string sLAMEString = sString.Substring(nLameOffset, 9);

								if (!sLAMEString.StartsWith("LAME"))
								{
									// Not a LAME tag
									break;
								}

								TrackInfo.LAMETag tagLAME = new TrackInfo.LAMETag();
								t.LAME = tagLAME;
								tagLAME.Version = sLAMEString;

								int nQuality = buffer[nLameOffset - 1];
								tagLAME.V = (100 - nQuality) / 10;
								tagLAME.Q = (100 - nQuality) % 10;
								int nInfoVBRTag = buffer[nLameOffset + 9];
								tagLAME.Rev = (nInfoVBRTag & 16) != 0 ? 1 : 0;
								switch (nInfoVBRTag)
								{
									case 1:
										tagLAME.VBRMethod = "CBR";
										break;
									case 2:
										tagLAME.VBRMethod = "ABR";
										break;
									case 3:
										tagLAME.VBRMethod = "VBR RH/Old";
										break;
									case 4:
										tagLAME.VBRMethod = "VBR MTRH";
										break;
									case 5:
										tagLAME.VBRMethod = "VBR MT/New";
										break;
									case 6:
										tagLAME.VBRMethod = "VBR";
										break;
									case 8:
										tagLAME.VBRMethod = "CBR 2-pass";
										break;
									case 9:
										tagLAME.VBRMethod = "ABR 2-pass";
										break;
									default:
										tagLAME.VBRMethod = "Unknown";
										break;
								}
								// LAME byte 10 is the lowpass frequency divided by 100
								tagLAME.LowPass = buffer[nLameOffset + 10] * 100 + " Hz";
								// LAME bytes 11-14 are peak signal amplitude for replay gain.  Don't care here.
								// LAME bytes 15 and 16 are for radio replay gain.  Don't care here.
								// LAME bytes 17 and 18 are for audiophile replay gain.  Don't care here.
								// LAME byte 19 is for encoding flags and ATH type
								int nEncodingFlags = buffer[nLameOffset + 19];
								bool bNSPSYTUNE = (nEncodingFlags & 16) != 0;
								bool bNSSAFEJOINT = (nEncodingFlags & 32) != 0;
								bool bNoGapNotLast = (nEncodingFlags & 64) != 0;
								bool bNoGapNotFirst = (nEncodingFlags & 128) != 0;
								int nATHType = nEncodingFlags & 15;
								// LAME byte 20 is for average bitrate for ABR or minimum bitrate for VBR (255 if >= 255)
								tagLAME.BitRateABRMinVBR = buffer[nLameOffset + 20];
								// LAME bytes 21-23 are for listing encoder delays.  Don't care here.
								// LAME byte 24 is for noise shaping and other settings
								int nOtherSettings = buffer[nLameOffset + 24];
								// Two LSBs are for noise shaping
								tagLAME.NoiseShapingMode = nOtherSettings & 3;
								// Next 3 LSBs are for stereo mode
								switch (nOtherSettings >> 3 & 7)
								{
									case 0:
										tagLAME.StereoMode = "Mono";
										break;
									case 1:
										tagLAME.StereoMode = "Stereo";
										break;
									case 2:
										tagLAME.StereoMode = "Dual";
										break;
									case 3:
										tagLAME.StereoMode = "Joint";
										break;
									case 4:
										tagLAME.StereoMode = "Force";
										break;
									case 5:
										tagLAME.StereoMode = "Auto";
										break;
									case 6:
										tagLAME.StereoMode = "Intensity";
										break;
									case 7:
									default:
										tagLAME.StereoMode = "Undefined";
										break;
								}
								// LAME byte 25 is for MP3 gain (signed 8 bit number)
								sbyte bGain = (sbyte)buffer[nLameOffset + 25];
								//tagLAME.AmpFactor = Math.Pow(2, (double)bGain / 4);
								tagLAME.Gain = bGain * 1.5;
								// LAME byte 26 is for surround info (only care about the 4th, 5th, and 6th LSBs)
								switch (buffer[nLameOffset + 26] >> 3 & 7)
								{
									case 0:
										tagLAME.SurroundMode = "None";
										break;
									case 1:
										tagLAME.SurroundMode = "Pro Logic";
										break;
									case 2:
										tagLAME.SurroundMode = "Pro Logic II";
										break;
									case 3:
										tagLAME.SurroundMode = "Ambisonic";
										break;
								}
								// LAME byte 27 is for more surround info.  Don't care here.
								// LAME bytes 28-31 are for the music length.  Don't care here.
								// LAME bytes 32-33 are for the music CRC.  Don't care here.
								// LAME bytes 34-35 are for the info tag CRC.  Don't care here.
							}
						}
					}
				}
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

		/// <summary>
		/// Gets the first picture in the given media file.
		/// </summary>
		/// <param name="sFile"></param>
		/// <returns></returns>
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
		/// Sets the first picture in the given media file to the given image file.
		/// </summary>
		/// <param name="sFile"></param>
		/// <returns></returns>
		public static bool SetImageForFile(string sFile, string sImageFile)
		{
			TagLib.File file = null;

			try
			{
				file = TagLib.File.Create(sFile);
				TagLib.IPicture[] pictures = new TagLib.IPicture[1];
				TagLib.Picture picture = new TagLib.Picture(sImageFile);
				pictures[0] = new TagLib.Id3v2.AttachedPictureFrame(picture);
				// This wipes out any and all existing attached pictures
				file.Tag.Pictures = pictures;

				try
				{
					DateTime dtTimestamp = File.GetLastWriteTime(sFile);

					file.Save();

					if (MediaUtil.Settings.RetainTimestamp)
					{
						// Restore original timestamp
						File.SetLastWriteTime(sFile, dtTimestamp);
					}
				}
				catch (Exception ex)
				{
					MediaLibrary.Errors.Add("Could not save tag data.  Make sure the file isn't open elsewhere.  Technical details:\r\n" + ex.Message);
					return false;
				}
			}
			catch (Exception ex)
			{
				MediaLibrary.Errors.Add("Error with " + sFile + ": " + ex.Message);
				return false;
			}

			return true;
		}

		/// <summary>
		/// Gets the MIME type (e.g. image/jpeg) for the first picture in the given media file.
		/// </summary>
		/// <param name="sFile"></param>
		/// <returns></returns>
		public static string GetImageMIMETypeForFile(string sFile)
		{
			TagLib.File file = null;

			try
			{
				file = TagLib.File.Create(sFile);

				if (file.Tag.Pictures.Length > 0)
				{
					TagLib.IPicture pict = file.Tag.Pictures[0];
					return pict.MimeType;
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine("Error with " + sFile + ": " + ex.Message);
			}

			return string.Empty;
		}

		/// <summary>
		/// Removes all images from the given media file.
		/// </summary>
		/// <param name="sFile"></param>
		/// <returns></returns>
		public static bool RemoveImagesFromFile(string sFile)
		{
			TagLib.File file = null;

			try
			{
				file = TagLib.File.Create(sFile);

				if (file.Tag.Pictures.Length > 0)
				{
					file.Tag.Pictures = new TagLib.IPicture[0];
					try
					{
						DateTime dtTimestamp = File.GetLastWriteTime(sFile);

						file.Save();

						if (MediaUtil.Settings.RetainTimestamp)
						{
							// Restore original timestamp
							File.SetLastWriteTime(sFile, dtTimestamp);
						}
					}
					catch (Exception ex)
					{
						MediaLibrary.Errors.Add("Could not save tag data.  Make sure the file isn't open elsewhere.  Technical details:\r\n" + ex.Message);
						return false;
					}
				}
			}
			catch (Exception ex)
			{
				MediaLibrary.Errors.Add("Error with " + sFile + ": " + ex.Message);
				return false;
			}

			return true;
		}

		/// <summary>
		/// If there are any images in the tag in sFile, saves the first one to the file sImageFile.
		/// </summary>
		/// <param name="sFile"></param>
		/// <param name="sImageFile"></param>
		/// <returns></returns>
		public static bool SaveImageFromFile(string sFile, string sImageFile)
		{
			TagLib.File file = null;

			try
			{
				file = TagLib.File.Create(sFile);

				if (file.Tag.Pictures.Length > 0)
				{
					TagLib.IPicture pict = file.Tag.Pictures[0];
					try
					{
						File.WriteAllBytes(sImageFile, pict.Data.Data);
					}
					catch (Exception ex)
					{
						MediaLibrary.Errors.Add("Could not save image to file.  Make sure the file isn't open elsewhere.  Technical details:\r\n" + ex.Message);
						return false;
					}
				}
			}
			catch (Exception ex)
			{
				MediaLibrary.Errors.Add("Error with " + sFile + ": " + ex.Message);
				return false;
			}

			return true;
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
		/// <param name="nMS">Number of milliseconds</param>
		/// <param name="bLong">Use long format (including fractions of a second)</param>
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

			if (!t.TrackNo.HasValue && file.Tag.Track != 0)
			{
				file.Tag.Track = 0;
			}
			else if (!(file.Tag.Track == 0 && t.TrackNo == null) && t.TrackNo.HasValue && file.Tag.Track != (uint)t.TrackNo)
			{
				file.Tag.Track = (uint)t.TrackNo;
				bHasChanges = true;
			}

			if (!t.TrackCount.HasValue && file.Tag.TrackCount != 0)
			{
				file.Tag.TrackCount = 0;
			}
			else if (!(file.Tag.TrackCount == 0 && t.TrackCount == null) && t.TrackCount.HasValue && file.Tag.TrackCount != (uint)t.TrackCount)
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

			if (!t.Year.HasValue && file.Tag.Year != 0)
			{
				file.Tag.Year = 0;
			}
			else if (!(file.Tag.Year == 0 && t.Year == null) && t.Year.HasValue && file.Tag.Year != (uint)t.Year)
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

			if (file.Tag.Comment != t.Comments)
			{
				file.Tag.Comment = t.Comments;
				bHasChanges = true;
			}

			// Save tags that TagLib doesn't normally support
			TagLib.Id3v2.Tag tagRaw = (TagLib.Id3v2.Tag)file.GetTag(TagLib.TagTypes.Id3v2);
			IEnumerable<TagLib.Id3v2.Frame> frames = tagRaw.GetFrames();
			string sOldOriginalArtist = null;
			string sOldPublisher = null;
			string sOldEncodedBy = null;

			foreach (TagLib.Id3v2.Frame frame in frames)
			{
				string sFrameID = frame.FrameId.ToString();
				switch (sFrameID)
				{
					case "TOPE":
						sOldOriginalArtist = frame.ToString();
						break;
					case "TPUB":
						sOldPublisher = frame.ToString();
						break;
					case "TENC":
						sOldEncodedBy = frame.ToString();
						break;
				}
			}

			if (sOldOriginalArtist != t.OriginalArtist)
			{
				tagRaw.SetTextFrame(System.Text.Encoding.ASCII.GetBytes("TOPE"), new string[] { t.OriginalArtist });
				bHasChanges = true;
			}

			if (sOldPublisher != t.Publisher)
			{
				tagRaw.SetTextFrame(System.Text.Encoding.ASCII.GetBytes("TPUB"), new string[] { t.Publisher });
				bHasChanges = true;
			}

			if (sOldEncodedBy != t.EncodedBy)
			{
				tagRaw.SetTextFrame(System.Text.Encoding.ASCII.GetBytes("TENC"), new string[] { t.EncodedBy });
				bHasChanges = true;
			}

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
