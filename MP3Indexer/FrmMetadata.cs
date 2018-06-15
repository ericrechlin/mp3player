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
	public partial class FrmMetadata : Form
	{
		private Image m_imgCurrent;
		private TrackInfo m_trackInfo;
		private ListViewItem m_lviEditing;
		private ListView m_lvAssociatedListView;
		private bool m_bIsLibraryItem = false;

		public FrmMetadata()
		{
			InitializeComponent();

			this.Icon = FrmMain.ApplicationIcon;
			this.Size = MediaUtil.Settings.DefaultMetadataSize;

			LoadDefaultGenres();
		}

		public void LoadMetadata(ListViewItem item)
		{
			LoadMetadata(item, false);
		}

		public void LoadMetadata(ListViewItem item, bool bIsLibraryItem)
		{
			m_bIsLibraryItem = bIsLibraryItem;
			m_lviEditing = item;
			m_trackInfo = item.Tag as TrackInfo;

			// Refresh the track info with the latest contents from the file
			m_txtFileName.Text = m_trackInfo.File;
			m_trackInfo = MediaUtil.GetTrackInfoForFile(m_trackInfo.File, true, true);
			if (m_trackInfo.Error.Length > 0)
			{
				FrmLibraryMaint.PublishErrors();
				return;
			}

			if (!m_bIsLibraryItem)
			{
				// Refresh the item in the playlist with the current info, as it may not have been loaded before.
				MediaUtil.RefreshPlaylistListViewItem(m_trackInfo, item);
			}

			m_txtTitle.Text = m_trackInfo.Title;
			m_txtArtist.Text = m_trackInfo.Artist;
			m_txtAlbum.Text = m_trackInfo.Album;
			m_txtAlbumArtist.Text = m_trackInfo.AlbumArtist;
			m_txtOriginalArtist.Text = m_trackInfo.OriginalArtist;
			m_txtEncodedBy.Text = m_trackInfo.EncodedBy;
			m_txtPublisher.Text = m_trackInfo.Publisher;
			m_txtYear.Text = Convert.ToString(m_trackInfo.Year);
			m_txtTrack.Text = Convert.ToString(m_trackInfo.TrackNo);
			m_txtTrackCount.Text = Convert.ToString(m_trackInfo.TrackCount);
			m_cbxGenre.Text = m_trackInfo.Genre;
			m_txtComments.Text = m_trackInfo.Comments;
			m_imgCurrent = m_trackInfo.AlbumArt;
			m_txtCodec.Text = m_trackInfo.CodecDescription;
			m_txtBitRate.Text = m_trackInfo.BitRate.ToString() + " kbps" + (m_trackInfo.IsVBR ? " (VBR)" : " (CBR)");
			m_txtSampleRate.Text = m_trackInfo.SampleRate.ToString() + " Hz";
			m_txtChannels.Text = m_trackInfo.Channels.ToString();
			m_txtTimestamp.Text = m_trackInfo.Timestamp.ToString("d") + " " + m_trackInfo.Timestamp.ToString("T");
			m_txtFileSize.Text = m_trackInfo.Size.ToString("#,###");
			m_txtRename.Text = Path.GetFileName(m_trackInfo.File);

			m_btnSaveArt.Enabled = (m_imgCurrent != null);
			m_btnRemoveArt.Enabled = (m_imgCurrent != null);

			if (m_trackInfo.Duration.HasValue)
			{
				m_txtDuration.Text = MediaUtil.MSToTime((int)m_trackInfo.Duration, true);
			}
			else
			{
				m_txtDuration.Text = "0:00.000";
			}

			DateTime dtLastPlayed;
			int nPlays = MediaLibrary.GetPlayCount(m_trackInfo, out dtLastPlayed);
			m_txtPlays.Text = nPlays.ToString();
			m_txtLastPlayed.Text = string.Empty;
			m_txtUniqueID.Text = m_trackInfo.Hash;
			if (nPlays > 0)
			{
				m_txtLastPlayed.Text = dtLastPlayed.ToString();
			}

			if (m_trackInfo.LAME != null)
			{
				// Format the "LAME3.92 " or whatever string as "LAME 3.92"
				m_txtEncoder.Text = m_trackInfo.LAME.Version.Substring(0, 4) + " " + m_trackInfo.LAME.Version.Substring(4).Trim() + ", V=" + m_trackInfo.LAME.V + ", q=" + m_trackInfo.LAME.Q;
				m_txtSurround.Text = m_trackInfo.LAME.SurroundMode;
				m_txtStereo.Text = m_trackInfo.LAME.StereoMode;
				m_txtCutoff.Text = m_trackInfo.LAME.LowPass;

				if (m_trackInfo.LAME.Gain != 0)
				{
					m_txtStereo.Text += ", gain " + m_trackInfo.LAME.Gain + " dB";
				}

				m_txtBitRateLAME.Text = m_trackInfo.LAME.VBRMethod;

				if (m_trackInfo.LAME.BitRateABRMinVBR > 0)
				{
					string sRate = (m_trackInfo.LAME.BitRateABRMinVBR > 254) ? ">255" : m_trackInfo.LAME.BitRateABRMinVBR.ToString() + " kbps";
					if (m_trackInfo.LAME.VBRMethod.Contains("ABR"))
					{
						m_txtBitRateLAME.Text += ", avg " + sRate;
					}
					else
					{
						m_txtBitRateLAME.Text += ", min " + sRate;
					}
				}

				m_grpLAME.Visible = true;
			}
			else
			{
				m_grpLAME.Visible = false;
			}

			m_pbAlbumArt_SizeChanged(null, null);
		}

		private class PnlNoFlicker : Panel
		{
			/// <summary>
			/// Prevent the comments textbox from flickering when resizing
			/// </summary>
			protected override CreateParams CreateParams
			{
				get
				{
					const int WS_EX_COMPOSITED = 0x02000000;
					CreateParams cp = base.CreateParams;
					cp.ExStyle |= WS_EX_COMPOSITED;
					return cp;
				}
			}
		}

		#region Load Genres

		private void LoadDefaultGenres()
		{
			m_cbxGenre.Items.Add("Blues");
			m_cbxGenre.Items.Add("Classic Rock");
			m_cbxGenre.Items.Add("Country");
			m_cbxGenre.Items.Add("Dance");
			m_cbxGenre.Items.Add("Disco");
			m_cbxGenre.Items.Add("Funk");
			m_cbxGenre.Items.Add("Grunge");
			m_cbxGenre.Items.Add("Hip-Hop");
			m_cbxGenre.Items.Add("Jazz");
			m_cbxGenre.Items.Add("Metal");
			m_cbxGenre.Items.Add("New Age");
			m_cbxGenre.Items.Add("Oldies");
			m_cbxGenre.Items.Add("Other");
			m_cbxGenre.Items.Add("Pop");
			m_cbxGenre.Items.Add("Rhythm and Blues");
			m_cbxGenre.Items.Add("Rap");
			m_cbxGenre.Items.Add("Reggae");
			m_cbxGenre.Items.Add("Rock");
			m_cbxGenre.Items.Add("Techno");
			m_cbxGenre.Items.Add("Industrial");
			m_cbxGenre.Items.Add("Alternative");
			m_cbxGenre.Items.Add("Ska");
			m_cbxGenre.Items.Add("Death Metal");
			m_cbxGenre.Items.Add("Pranks");
			m_cbxGenre.Items.Add("Soundtrack");
			m_cbxGenre.Items.Add("Euro-Techno");
			m_cbxGenre.Items.Add("Ambient");
			m_cbxGenre.Items.Add("Trip-Hop");
			m_cbxGenre.Items.Add("Vocal");
			m_cbxGenre.Items.Add("Jazz & Funk");
			m_cbxGenre.Items.Add("Fusion");
			m_cbxGenre.Items.Add("Trance");
			m_cbxGenre.Items.Add("Classical");
			m_cbxGenre.Items.Add("Instrumental");
			m_cbxGenre.Items.Add("Acid");
			m_cbxGenre.Items.Add("House");
			m_cbxGenre.Items.Add("Game");
			m_cbxGenre.Items.Add("Sound Clip");
			m_cbxGenre.Items.Add("Gospel");
			m_cbxGenre.Items.Add("Noise");
			m_cbxGenre.Items.Add("Alternative Rock");
			m_cbxGenre.Items.Add("Bass");
			m_cbxGenre.Items.Add("Soul");
			m_cbxGenre.Items.Add("Punk");
			m_cbxGenre.Items.Add("Space");
			m_cbxGenre.Items.Add("Meditative");
			m_cbxGenre.Items.Add("Instrumental Pop");
			m_cbxGenre.Items.Add("Instrumental Rock");
			m_cbxGenre.Items.Add("Ethnic");
			m_cbxGenre.Items.Add("Gothic");
			m_cbxGenre.Items.Add("Darkwave");
			m_cbxGenre.Items.Add("Techno-Industrial");
			m_cbxGenre.Items.Add("Electronic");
			m_cbxGenre.Items.Add("Pop-Folk");
			m_cbxGenre.Items.Add("Eurodance");
			m_cbxGenre.Items.Add("Dream");
			m_cbxGenre.Items.Add("Southern Rock");
			m_cbxGenre.Items.Add("Comedy");
			m_cbxGenre.Items.Add("Cult");
			m_cbxGenre.Items.Add("Gangsta");
			m_cbxGenre.Items.Add("Top 40");
			m_cbxGenre.Items.Add("Christian Rap");
			m_cbxGenre.Items.Add("Pop/Funk");
			m_cbxGenre.Items.Add("Jungle");
			m_cbxGenre.Items.Add("Native American");
			m_cbxGenre.Items.Add("Cabaret");
			m_cbxGenre.Items.Add("New Wave");
			m_cbxGenre.Items.Add("Psychedelic");
			m_cbxGenre.Items.Add("Rave");
			m_cbxGenre.Items.Add("Showtunes");
			m_cbxGenre.Items.Add("Trailer");
			m_cbxGenre.Items.Add("Lo-Fi");
			m_cbxGenre.Items.Add("Tribal");
			m_cbxGenre.Items.Add("Acid Punk");
			m_cbxGenre.Items.Add("Acid Jazz");
			m_cbxGenre.Items.Add("Polka");
			m_cbxGenre.Items.Add("Retro");
			m_cbxGenre.Items.Add("Musical");
			m_cbxGenre.Items.Add("Rock & Roll");
			m_cbxGenre.Items.Add("Hard Rock");
			m_cbxGenre.Items.Add("Folk");
			m_cbxGenre.Items.Add("Folk-Rock");
			m_cbxGenre.Items.Add("National Folk");
			m_cbxGenre.Items.Add("Swing");
			m_cbxGenre.Items.Add("Fast Fusion");
			m_cbxGenre.Items.Add("Bebop");
			m_cbxGenre.Items.Add("Latin");
			m_cbxGenre.Items.Add("Revival");
			m_cbxGenre.Items.Add("Celtic");
			m_cbxGenre.Items.Add("Bluegrass");
			m_cbxGenre.Items.Add("Avantgarde");
			m_cbxGenre.Items.Add("Gothic Rock");
			m_cbxGenre.Items.Add("Progressive Rock");
			m_cbxGenre.Items.Add("Psychedelic Rock");
			m_cbxGenre.Items.Add("Symphonic Rock");
			m_cbxGenre.Items.Add("Slow Rock");
			m_cbxGenre.Items.Add("Big Band");
			m_cbxGenre.Items.Add("Chorus");
			m_cbxGenre.Items.Add("Easy Listening");
			m_cbxGenre.Items.Add("Acoustic");
			m_cbxGenre.Items.Add("Humour");
			m_cbxGenre.Items.Add("Speech");
			m_cbxGenre.Items.Add("Chanson");
			m_cbxGenre.Items.Add("Opera");
			m_cbxGenre.Items.Add("Chamber Music");
			m_cbxGenre.Items.Add("Sonata");
			m_cbxGenre.Items.Add("Symphony");
			m_cbxGenre.Items.Add("Booty Bass");
			m_cbxGenre.Items.Add("Primus");
			m_cbxGenre.Items.Add("Porn groove");
			m_cbxGenre.Items.Add("Satire");
			m_cbxGenre.Items.Add("Slow Jam");
			m_cbxGenre.Items.Add("Club");
			m_cbxGenre.Items.Add("Tango");
			m_cbxGenre.Items.Add("Samba");
			m_cbxGenre.Items.Add("Folklore");
			m_cbxGenre.Items.Add("Ballad");
			m_cbxGenre.Items.Add("Power Ballad");
			m_cbxGenre.Items.Add("Rhythmic Soul");
			m_cbxGenre.Items.Add("Freestyle");
			m_cbxGenre.Items.Add("Duet");
			m_cbxGenre.Items.Add("Punk Rock");
			m_cbxGenre.Items.Add("Drum Solo");
			m_cbxGenre.Items.Add("A capella");
			m_cbxGenre.Items.Add("Euro-House");
			m_cbxGenre.Items.Add("Dance Hall");
			m_cbxGenre.Items.Add("Goa");
			m_cbxGenre.Items.Add("Drum & Bass");
			m_cbxGenre.Items.Add("Club-House");
			m_cbxGenre.Items.Add("Hardcore Techno");
			m_cbxGenre.Items.Add("Terror");
			m_cbxGenre.Items.Add("Indie");
			m_cbxGenre.Items.Add("BritPop");
			m_cbxGenre.Items.Add("Afro-punk");
			m_cbxGenre.Items.Add("Polsk Punk");
			m_cbxGenre.Items.Add("Beat");
			m_cbxGenre.Items.Add("Christian Gangsta Rap");
			m_cbxGenre.Items.Add("Heavy Metal");
			m_cbxGenre.Items.Add("Black Metal");
			m_cbxGenre.Items.Add("Crossover");
			m_cbxGenre.Items.Add("Contemporary Christian");
			m_cbxGenre.Items.Add("Christian Rock");
			m_cbxGenre.Items.Add("Merengue");
			m_cbxGenre.Items.Add("Salsa");
			m_cbxGenre.Items.Add("Thrash Metal");
			m_cbxGenre.Items.Add("Anime");
			m_cbxGenre.Items.Add("Jpop");
			m_cbxGenre.Items.Add("Synthpop");
			m_cbxGenre.Items.Add("Abstract");
			m_cbxGenre.Items.Add("Art Rock");
			m_cbxGenre.Items.Add("Baroque");
			m_cbxGenre.Items.Add("Bhangra");
			m_cbxGenre.Items.Add("Big Beat");
			m_cbxGenre.Items.Add("Breakbeat");
			m_cbxGenre.Items.Add("Chillout");
			m_cbxGenre.Items.Add("Downtempo");
			m_cbxGenre.Items.Add("Dub");
			m_cbxGenre.Items.Add("EBM");
			m_cbxGenre.Items.Add("Eclectic");
			m_cbxGenre.Items.Add("Electro");
			m_cbxGenre.Items.Add("Electroclash");
			m_cbxGenre.Items.Add("Emo");
			m_cbxGenre.Items.Add("Experimental");
			m_cbxGenre.Items.Add("Garage");
			m_cbxGenre.Items.Add("Global");
			m_cbxGenre.Items.Add("IDM");
			m_cbxGenre.Items.Add("Illbient");
			m_cbxGenre.Items.Add("Industro-Goth");
			m_cbxGenre.Items.Add("Jam Band");
			m_cbxGenre.Items.Add("Krautrock");
			m_cbxGenre.Items.Add("Leftfield");
			m_cbxGenre.Items.Add("Lounge");
			m_cbxGenre.Items.Add("Math Rock");
			m_cbxGenre.Items.Add("New Romantic");
			m_cbxGenre.Items.Add("Nu-Breakz");
			m_cbxGenre.Items.Add("Post-Punk");
			m_cbxGenre.Items.Add("Post-Rock");
			m_cbxGenre.Items.Add("Psytrance");
			m_cbxGenre.Items.Add("Shoegaze");
			m_cbxGenre.Items.Add("Space Rock");
			m_cbxGenre.Items.Add("Trop Rock");
			m_cbxGenre.Items.Add("World Music");
			m_cbxGenre.Items.Add("Neoclassical");
			m_cbxGenre.Items.Add("Audiobook");
			m_cbxGenre.Items.Add("Audio Theatre");
			m_cbxGenre.Items.Add("Neue Deutsche Welle");
			m_cbxGenre.Items.Add("Podcast");
			m_cbxGenre.Items.Add("Indie Rock");
			m_cbxGenre.Items.Add("G-Funk");
			m_cbxGenre.Items.Add("Dubstep");
			m_cbxGenre.Items.Add("Garage Rock");
			m_cbxGenre.Items.Add("Psybient");
		}

		#endregion Load Genres

		#region Properties

		public ListView AssociatedListView
		{
			get { return m_lvAssociatedListView; }
			set { m_lvAssociatedListView = value; }
		}

		#endregion Properties

		#region Event Handlers

		private void m_pbAlbumArt_SizeChanged(object sender, EventArgs e)
		{
			if (m_imgCurrent != null)
			{
				m_pbAlbumArt.Image = MediaUtil.ShrinkToFit(m_imgCurrent, m_pbAlbumArt.Width, m_pbAlbumArt.Height);
			}
			else
			{
				m_pbAlbumArt.Image = null;
			}
		}

		/// <summary>
		/// Reloads the screen from the ID3 tag.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnRefresh_Click(object sender, EventArgs e)
		{
			if (m_lviEditing != null)
			{
				LoadMetadata(m_lviEditing, m_bIsLibraryItem);
			}
		}

		/// <summary>
		/// Saves the field values to the ID3 tag.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnSave_Click(object sender, EventArgs e)
		{
			if (m_trackInfo != null)
			{
				m_trackInfo.File = m_txtFileName.Text;
				m_trackInfo.Title = m_txtTitle.Text;
				m_trackInfo.Artist = m_txtArtist.Text;
				m_trackInfo.Album = m_txtAlbum.Text;
				m_trackInfo.AlbumArtist = m_txtAlbumArtist.Text;
				m_trackInfo.OriginalArtist = m_txtOriginalArtist.Text;
				m_trackInfo.EncodedBy = m_txtEncodedBy.Text;
				m_trackInfo.Publisher = m_txtPublisher.Text;
				m_trackInfo.Genre = m_cbxGenre.Text;
				m_trackInfo.Comments = m_txtComments.Text;

				int nYear;
				if (Int32.TryParse(m_txtYear.Text, out nYear))
				{
					m_trackInfo.Year = nYear;
				}
				else
				{
					m_trackInfo.Year = null;
				}

				int nTrackNo;
				if (Int32.TryParse(m_txtTrack.Text, out nTrackNo))
				{
					m_trackInfo.TrackNo = nTrackNo;
				}
				else
				{
					m_trackInfo.TrackNo = null;
				}

				int nTrackCount;
				if (Int32.TryParse(m_txtTrackCount.Text, out nTrackCount))
				{
					m_trackInfo.TrackCount = nTrackCount;
				}
				else
				{
					m_trackInfo.TrackCount = null;
				}

				bool bReturn = MediaUtil.UpdateTrackInfoToFile(m_trackInfo);
				if (!bReturn)
				{
					FrmLibraryMaint.PublishErrors();
					return;
				}

				if (MediaLibrary.IsFileInLibrary(m_trackInfo.File))
				{
					// If file is already in the library, refresh the library with the file's new metadata
					MediaLibrary.AddFileToLibrary(m_trackInfo.File, true, true);
					FrmLibraryMaint.PublishErrors();
				}

				if (m_bIsLibraryItem)
				{
					MediaUtil.RefreshLibraryListViewItem(m_trackInfo, m_lviEditing);
				}
				else
				{
					MediaUtil.RefreshPlaylistListViewItem(m_trackInfo, m_lviEditing);
				}
			}
		}

		/// <summary>
		/// Shows the metadata for the previous track in the list.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnPrevious_Click(object sender, EventArgs e)
		{
			int nIndex = m_lvAssociatedListView.Items.IndexOf(m_lviEditing);
			if (nIndex - 1 >= 0)
			{
				LoadMetadata(m_lvAssociatedListView.Items[nIndex - 1], m_bIsLibraryItem);
			}
			else
			{
				LoadMetadata(m_lvAssociatedListView.Items[m_lvAssociatedListView.Items.Count - 1], m_bIsLibraryItem);
			}
		}

		/// <summary>
		/// Shows the metadata for the previous track in the list.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnNext_Click(object sender, EventArgs e)
		{
			int nIndex = m_lvAssociatedListView.Items.IndexOf(m_lviEditing);
			if (nIndex + 1 < m_lvAssociatedListView.Items.Count)
			{
				LoadMetadata(m_lvAssociatedListView.Items[nIndex + 1], m_bIsLibraryItem);
			}
			else
			{
				LoadMetadata(m_lvAssociatedListView.Items[0], m_bIsLibraryItem);
			}
		}

		private void m_btnClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void m_btnDelete_Click(object sender, EventArgs e)
		{
			if (m_txtFileName.Text.Length == 0)
			{
				return;
			}

			DialogResult dr = MessageBox.Show("Are you sure you want to delete this file, and remove it from the library if it is in one?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dr == DialogResult.Yes)
			{
				try
				{
					FileSystem.RecycleFile(m_txtFileName.Text);
					MediaLibrary.DeleteFile(m_txtFileName.Text);
					m_lvAssociatedListView.Items.Remove(m_lviEditing);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}

		private void m_btnShowFolder_Click(object sender, EventArgs e)
		{
			try
			{
				System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo("explorer.exe", "/select,\"" + m_txtFileName.Text + "\"");
				System.Diagnostics.Process.Start(psi);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void m_btnRename_Click(object sender, EventArgs e)
		{
			if (m_txtFileName.Text.Length == 0)
			{
				return;
			}

			try
			{
				string sSourceFile = m_trackInfo.File;
				string sDestFile = Path.GetFullPath(Path.GetDirectoryName(m_trackInfo.File) + "\\" + m_txtRename.Text);
				File.Move(sSourceFile, sDestFile);
				MediaLibrary.MoveFile(sSourceFile, sDestFile);
				m_trackInfo.File = sDestFile;
				m_txtFileName.Text = sDestFile;

				if (m_bIsLibraryItem)
				{
					MediaUtil.RefreshLibraryListViewItem(m_trackInfo, m_lviEditing);
				}
				else
				{
					MediaUtil.RefreshPlaylistListViewItem(m_trackInfo, m_lviEditing);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error Renaming File", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		/// <summary>
		/// Remember the last window size when closing if not maximized.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void FrmMetadata_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (this.WindowState != FormWindowState.Maximized)
			{
				MediaUtil.Settings.DefaultMetadataSize = this.Size;
			}
		}

		/// <summary>
		/// Saves the artwork for the opened media file to a file.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnSaveArt_Click(object sender, EventArgs e)
		{
			string sType = MediaUtil.GetImageMIMETypeForFile(m_trackInfo.File);
			SaveFileDialog sfd = new SaveFileDialog();
			switch (sType)
			{
				case "image/jpeg":
					sfd.Filter = "JPEG Image (*.jpg)|*.jpg|All Files (*.*)|*.*";
					break;
				case "image/png":
					sfd.Filter = "PNG Image (*.png)|*.png|All Files (*.*)|*.*";
					break;
				case "image/gif":
					sfd.Filter = "GIF Image (*.gif)|*.gif|All Files (*.*)|*.*";
					break;
				case "image/bmp":
					sfd.Filter = "BMP Image (*.bmp)|*.bmp|All Files (*.*)|*.*";
					break;
				default:
					sfd.Filter = "All Files (*.*)|*.*";
					break;
			}
			sfd.RestoreDirectory = true;
			
			if (sfd.ShowDialog() == DialogResult.OK)
			{
				if (!MediaUtil.SaveImageFromFile(m_trackInfo.File, sfd.FileName))
				{
					FrmLibraryMaint.PublishErrors();
				}
			}
		}

		/// <summary>
		/// Removes all artwork from the opened media file.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnRemoveArt_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you sure you want to remove all album art from this media file?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				if (MediaUtil.RemoveImagesFromFile(m_trackInfo.File))
				{
					m_imgCurrent = null;
					m_trackInfo.AlbumArt = null;
					m_pbAlbumArt_SizeChanged(null, null);
					m_btnSaveArt.Enabled = false;
					m_btnRemoveArt.Enabled = false;
				}
				else
				{
					FrmLibraryMaint.PublishErrors();
				}
			}
		}

		/// <summary>
		/// Allows the user to pick an image file and loads it into the media file as the first album art image.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnLoadArt_Click(object sender, EventArgs e)
		{
			OpenFileDialog ofd = new OpenFileDialog();
			ofd.Filter = "Images (*.jpg; *.jpeg; *.png; *.gif; *.bmp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp|JPEG Image (*.jpg; *.jpeg)|*.jpg;*.jpeg|PNG Image (*.png)|*.png|GIF Image (*.gif)|*.gif|BMP Image (*.bmp)|*.bmp|All Files (*.*)|*.*";
			ofd.RestoreDirectory = true;

			if (ofd.ShowDialog() == DialogResult.OK)
			{
				if (MediaUtil.SetImageForFile(m_trackInfo.File, ofd.FileName))
				{
					m_trackInfo.AlbumArt = MediaUtil.GetImageForFile(m_trackInfo.File);
					m_imgCurrent = m_trackInfo.AlbumArt;
					m_pbAlbumArt_SizeChanged(null, null);
					m_btnSaveArt.Enabled = true;
					m_btnRemoveArt.Enabled = true;
				}
				else
				{
					FrmLibraryMaint.PublishErrors();
				}
			}
		}

		/// <summary>
		/// Allow files to be dropped onto the album art tab.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_tbpAlbumArt_DragEnter(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop) || e.Data.GetDataPresent("System.String"))
			{
				e.Effect = DragDropEffects.Copy;
			}
		}

		/// <summary>
		/// Sets the album art to the first file dropped onto the album art tab.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_tbpAlbumArt_DragDrop(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent("System.String"))
			{
				// We have a dropped image from a web browser
				string sURL = (string)e.Data.GetData("System.String");
				string sTempFile = m_trackInfo.File + ".ImageFile";

				try
				{
					this.UseWaitCursor = true;
					using (System.Net.WebClient client = new System.Net.WebClient())
					{
						client.DownloadFile(sURL, sTempFile);
					}
					this.UseWaitCursor = false;

					if (MediaUtil.SetImageForFile(m_trackInfo.File, sTempFile))
					{
						m_trackInfo.AlbumArt = MediaUtil.GetImageForFile(m_trackInfo.File);
						m_imgCurrent = m_trackInfo.AlbumArt;
						m_pbAlbumArt_SizeChanged(null, null);
						m_btnSaveArt.Enabled = true;
						m_btnRemoveArt.Enabled = true;
					}
					else
					{
						FrmLibraryMaint.PublishErrors();
					}
					File.Delete(sTempFile);
				}
				catch (Exception ex)
				{
					MediaLibrary.Errors.Add("Could not save image to file.  Make sure the file isn't open elsewhere.  Technical details:\r\n" + ex.Message);
					FrmLibraryMaint.PublishErrors();
				}
			}
			else if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				// We have a dropped file
				string[] asFilesToLoad = (string[])e.Data.GetData(DataFormats.FileDrop);
				if (asFilesToLoad.Length > 0 && MediaUtil.SetImageForFile(m_trackInfo.File, asFilesToLoad[0]))
				{
					m_trackInfo.AlbumArt = MediaUtil.GetImageForFile(m_trackInfo.File);
					m_imgCurrent = m_trackInfo.AlbumArt;
					m_pbAlbumArt_SizeChanged(null, null);
					m_btnSaveArt.Enabled = true;
					m_btnRemoveArt.Enabled = true;
				}
				else
				{
					FrmLibraryMaint.PublishErrors();
				}
			}
		}

		#endregion Event Handlers

	}
}