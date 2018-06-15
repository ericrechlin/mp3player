using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace MP3Player
{
	public class TrackInfo
	{

		#region Basic Properties

		private string m_sArtist;
		public string Artist
		{
			get { return m_sArtist; }
			set { m_sArtist = value; }
		}

		private string m_sTitle;
		public string Title
		{
			get { return m_sTitle; }
			set { m_sTitle = value; }
		}

		private string m_sAlbum;
		public string Album
		{
			get { return m_sAlbum; }
			set { m_sAlbum = value; }
		}

		private string m_sTrack;
		public string Track
		{
			get { return m_sTrack; }
			set { m_sTrack = value; }
		}

		private int? m_nYear;
		public int? Year
		{
			get { return m_nYear; }
			set { m_nYear = value; }
		}

		private string m_sGenre;
		public string Genre
		{
			get { return m_sGenre; }
			set { m_sGenre = value; }
		}

		/// <summary>
		/// Gets or sets the track length in milliseconds
		/// </summary>
		private int? m_nDuration;
		public int? Duration
		{
			get { return m_nDuration; }
			set { m_nDuration = value; }
		}

		private int m_nBitRate;
		public int BitRate
		{
			get { return m_nBitRate; }
			set { m_nBitRate = value; }
		}

		private string m_sFile;
		public string File
		{
			get { return m_sFile; }
			set { m_sFile = value; }
		}

		#endregion Basic Properties

		#region Extended Properties

		private Image m_imgAlbumArt;
		public Image AlbumArt
		{
			get { return m_imgAlbumArt; }
			set { m_imgAlbumArt = value; }
		}

		private string m_sAlbumArtist;
		public string AlbumArtist
		{
			get { return m_sAlbumArtist; }
			set { m_sAlbumArtist = value; }
		}

		private string m_sComments;
		public string Comments
		{
			get { return m_sComments; }
			set { m_sComments = value; }
		}

		private int m_nChannels;
		public int Channels
		{
			get { return m_nChannels; }
			set { m_nChannels = value; }
		}

		private int m_nSampleRate;
		public int SampleRate
		{
			get { return m_nSampleRate; }
			set { m_nSampleRate = value; }
		}

		private long m_nAudioStartOffset;
		public long AudioStartOffset
		{
			get { return m_nAudioStartOffset; }
			set { m_nAudioStartOffset = value; }
		}

		private long m_nAudioEndOffset;
		public long AudioEndOffset
		{
			get { return m_nAudioEndOffset; }
			set { m_nAudioEndOffset = value; }
		}

		private string m_sCodecDescription;
		public string CodecDescription
		{
			get { return m_sCodecDescription; }
			set { m_sCodecDescription = value; }
		}

		private bool m_bIsVBR = false;
		public bool IsVBR
		{
			get { return m_bIsVBR; }
			set { m_bIsVBR = value; }
		}

		private int? m_nTrackNo;
		public int? TrackNo
		{
			get { return m_nTrackNo; }
			set { m_nTrackNo = value; }
		}

		private int? m_nTrackCount;
		public int? TrackCount
		{
			get { return m_nTrackCount; }
			set { m_nTrackCount = value; }
		}

		private DateTime m_dtTimestamp;
		public DateTime Timestamp
		{
			get { return m_dtTimestamp; }
			set { m_dtTimestamp = value; }
		}

		private Int64 m_nSize;
		public Int64 Size
		{
			get { return m_nSize; }
			set { m_nSize = value; }
		}

		private bool m_bFlagged = false;
		public bool Flagged
		{
			get { return m_bFlagged; }
			set { m_bFlagged = value; }
		}

		private LAMETag m_oLAME = null;
		public LAMETag LAME
		{
			get { return m_oLAME; }
			set { m_oLAME = value; }
		}

		public class LAMETag
		{
			private string m_sVersion;
			public string Version
			{
				get { return m_sVersion; }
				set { m_sVersion = value; }
			}

			private int m_nV;
			public int V
			{
				get { return m_nV; }
				set { m_nV = value; }
			}

			private int m_nQ;
			public int Q
			{
				get { return m_nQ; }
				set { m_nQ = value; }
			}

			private int m_nRev;
			public int Rev
			{
				get { return m_nRev; }
				set { m_nRev = value; }
			}

			private string m_sVBRMethod;
			public string VBRMethod
			{
				get { return m_sVBRMethod; }
				set { m_sVBRMethod = value; }
			}

			private string m_sLowPass;
			public string LowPass
			{
				get { return m_sLowPass; }
				set { m_sLowPass = value; }
			}

			private int m_nBitRateABRMinVBR;
			public int BitRateABRMinVBR
			{
				get { return m_nBitRateABRMinVBR; }
				set { m_nBitRateABRMinVBR = value; }
			}

			private int m_nNoiseShapingMode;
			public int NoiseShapingMode
			{
				get { return m_nNoiseShapingMode; }
				set { m_nNoiseShapingMode = value; }
			}

			private string m_sStereoMode;
			public string StereoMode
			{
				get { return m_sStereoMode; }
				set { m_sStereoMode = value; }
			}

			private double m_dGain;
			public double Gain
			{
				get { return m_dGain; }
				set { m_dGain = value; }
			}

			private string m_sSurroundMode;
			public string SurroundMode
			{
				get { return m_sSurroundMode; }
				set { m_sSurroundMode = value; }
			}

		}

		#endregion Extended Properties

		#region Special Properties

		private string m_sOriginalArtist;
		public string OriginalArtist
		{
			get { return m_sOriginalArtist; }
			set { m_sOriginalArtist = value; }
		}

		private string m_sPublisher;
		public string Publisher
		{
			get { return m_sPublisher; }
			set { m_sPublisher = value; }
		}

		private string m_sEncodedBy;
		public string EncodedBy
		{
			get { return m_sEncodedBy; }
			set { m_sEncodedBy = value; }
		}

		#endregion Special Properties

		private string m_sError = string.Empty;
		public string Error
		{
			get { return m_sError; }
			set { m_sError = value; }
		}

		private string m_sHash = string.Empty;
		public string Hash
		{
			get { return m_sHash; }
			set { m_sHash = value; }
		}

		private bool m_bRefreshed = false;
		public bool RefreshedFromFile
		{
			get { return m_bRefreshed; }
			set { m_bRefreshed = value; }
		}

		private int m_nPlayCount;
		public int PlayCount
		{
			get { return m_nPlayCount; }
			set { m_nPlayCount = value; }
		}

		private DateTime m_dtLastPlay;
		public DateTime LastPlay
		{
			get { return m_dtLastPlay; }
			set { m_dtLastPlay = value; }
		}

		public override string ToString()
		{
			return m_sArtist;
		}

	}
}
