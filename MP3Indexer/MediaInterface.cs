using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace MP3Player
{
	public class MediaInterface : IDisposable
	{
		[DllImport("winmm.dll")]
		private static extern int mciSendString(string sCommand, StringBuilder sbReturn, int nReturnLength, IntPtr hwndCallback);

		[DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
		public static extern int GetShortPathName(string sLongPath,
					[MarshalAs(UnmanagedType.LPTStr)]StringBuilder sbShortPath,
					[MarshalAs(UnmanagedType.U4)]int nReturnLength);

		private bool m_bRepeat = false;
		private IntPtr m_ptrGUIFormHandle = IntPtr.Zero;
		public const int MM_MCINOTIFY = 0x3B9;
		private bool m_bIsPlaying = false;
		private bool m_bIsPaused = false;
		private int m_nLength = 0;
		private int m_nMCILength = 0;
		private string m_sMediaName;
		private int m_nMillisecondsPlayed = 0;
		private DateTime m_dtLastStarted = DateTime.Now;
		private bool m_bHasPlayedEnough = false;
		private int m_nUserSetVolume = 1000;
		private int m_nCurrentVolume = 0;
		private int m_nUserSetBalance = 500;
		private bool m_bFadeOut = false;
		private Timer m_tmrFader = new Timer();
		private bool m_bSmoothPlayPause = true;
		private bool m_bMuted = false;
		private string m_sTempFile = string.Empty;
		private bool m_bStopping = false;
		public event EventHandler<MediaErrorEventArgs> Error;

		private int SendCommand(string sCommand)
		{
			return SendCommand(sCommand, null, 0);
		}

		private int SendCommand(string sCommand, StringBuilder sbReturn, int nReturnLength)
		{
			return SendCommand(sCommand, sbReturn, nReturnLength, true);
		}

		private int SendCommand(string sCommand, StringBuilder sbReturn, int nReturnLength, bool bHandleError)
		{
			int nError = mciSendString(sCommand, sbReturn, nReturnLength, m_ptrGUIFormHandle);
			if (bHandleError && nError != 0)
			{
				OnError(new MediaErrorEventArgs(Convert.ToInt32(nError)));
			}
			return nError;
		}

		public MediaInterface()
		{
			m_tmrFader.Interval = 7;
			m_tmrFader.Tick += new EventHandler(m_tmrFader_Tick);
		}

		public bool Initialize(string sFileName, Control ctlContainer, int nStreamNo)
		{
			m_sMediaName = "MediaFile" + Process.GetCurrentProcess().Id + "S" + nStreamNo;
			m_sTempFile = m_sMediaName + ".mp3";
			if (ctlContainer != null)
			{
				m_ptrGUIFormHandle = ctlContainer.Handle;
			}
			TagLib.File file = null;

			try
			{
				file = TagLib.File.Create(sFileName);
				if (file.Properties.Duration != null)
				{
					m_nLength = (int)file.Properties.Duration.TotalMilliseconds;
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine("Error with " + sFileName + ": " + ex.Message);
				return false;
			}

			StringBuilder sb = new StringBuilder(1024);
			GetShortPathName(sFileName, sb, 1024);
			string sShortFileName = sb.ToString();
			string sCommand = "open \"" + sShortFileName + "\" type mpegvideo alias " + m_sMediaName;
			int nReturn = SendCommand(sCommand, null, 0, false);
			if (nReturn == 277)
			{
				// This is the MCIERR_INTERNAL error, usually caused by a large ID3v2 tag.
				// Only seems to happen on some systems.  Attempt to work around it by stripping the 
				// tags, writing the data to a temporary file, and playing that.
				int nSize = (int)(file.InvariantEndPosition - file.InvariantStartPosition);
				try
				{
					using (FileStream fs = new FileStream(sShortFileName, FileMode.Open, FileAccess.Read))
					{
						byte[] buffer = new byte[nSize];
						fs.Seek(file.InvariantStartPosition, SeekOrigin.Begin);
						fs.Read(buffer, 0, nSize);
						Directory.SetCurrentDirectory(Program.WorkingDirectory);
						File.WriteAllBytes(m_sTempFile, buffer);
					}
					sCommand = "open \"" + m_sTempFile + "\" type mpegvideo alias " + m_sMediaName;
					nReturn = SendCommand(sCommand, null, 0, false);
				}
				catch (Exception ex)
				{
					// TODO: Should use OnError instead somehow
					MessageBox.Show("Error writing temporary file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return false;
				}
			}

			if (nReturn > 0)
			{
				OnError(new MediaErrorEventArgs(Convert.ToInt32(nReturn)));
				return false;
			}

			SendCommand("set " + m_sMediaName + " time format milliseconds");
			SendCommand("set " + m_sMediaName + " seek exactly on");

			sb = new StringBuilder(128);
			SendCommand("status " + m_sMediaName + " length", sb, 128);
			if (sb.Length > 0)
			{
				m_nMCILength = Convert.ToInt32(sb.ToString());
			}

			return true;
		}

		public bool Repeat
		{
			get { return m_bRepeat; }
			set { m_bRepeat = value; }
		}

		public bool IsPlaying
		{
			get { return m_bIsPlaying; }
		}

		public bool IsPaused
		{
			get { return m_bIsPaused; }
		}

		public int Length
		{
			get { return m_nLength; }
		}

		public bool HasPlayedEnough
		{
			get { return m_bHasPlayedEnough; }
			set { m_bHasPlayedEnough = value; }
		}

		public bool SmoothPlayPause
		{
			set { m_bSmoothPlayPause = value; }
		}

		public bool Muted
		{
			get { return m_bMuted; }
			set
			{
				if (!value)
				{
					SendCommand("setaudio " + m_sMediaName + " volume to " + m_nUserSetVolume);
					m_bMuted = false;
				}
				else
				{
					SendCommand("setaudio " + m_sMediaName + " volume to " + 0);
					m_bMuted = true;
				}
			}
		}

		public void Play()
		{
			if (!m_bIsPlaying || m_bIsPaused)
			{
				if (m_bSmoothPlayPause)
				{
					SendCommand("setaudio " + m_sMediaName + " volume to 0");
				}

				string sCommand = "play " + m_sMediaName;
				if (m_bRepeat)
				{
					sCommand += " REPEAT";
				}
				sCommand += " notify";
				SendCommand(sCommand);

				m_bIsPlaying = true;
				m_bIsPaused = false;
				m_dtLastStarted = DateTime.Now;

				if (m_bSmoothPlayPause && !this.Muted)
				{
					FadeIn();
				}
			}
		}

		public void Stop()
		{
			if (m_bStopping)
			{
				m_bStopping = false;
				return;
			}

			m_bStopping = true;
			SendCommand("seek " + m_sMediaName + " to 0");
			SendCommand("stop " + m_sMediaName);
			m_bIsPaused = false;
			m_bIsPlaying = false;
			m_nMillisecondsPlayed = 0;
			m_bStopping = false;
		}

		public void Pause()
		{
			if (m_bSmoothPlayPause && !this.Muted)
			{
				FadeOut();
			}
			else
			{
				DoPause();
			}
		}

		private void DoPause()
		{
			SendCommand("pause " + m_sMediaName);
			m_bIsPaused = true;
			TimeSpan tsPlayed = DateTime.Now - m_dtLastStarted;
			m_nMillisecondsPlayed += (int)tsPlayed.TotalMilliseconds;
		}

		public void FadeIn()
		{
			m_bFadeOut = false;
			m_tmrFader.Start();
		}

		public void FadeOut()
		{
			m_bFadeOut = true;
			m_tmrFader.Start();
		}

		public void Seek(int nMilliseconds)
		{
			if (nMilliseconds > m_nLength || m_nMCILength == 0 || m_nLength == 0)
			{
				return;
			}

			int nMCIPosition = Convert.ToInt32(nMilliseconds / (double)m_nLength * m_nMCILength);
			System.Diagnostics.Debug.WriteLine("seeking to " + nMilliseconds + " ms, MCI position " + nMCIPosition + "; length is " + m_nLength + ", MCI length is " + m_nMCILength);
			SendCommand("seek " + m_sMediaName + " to " + nMCIPosition);
			m_nMillisecondsPlayed = nMilliseconds;
			if (m_bIsPlaying && !m_bIsPaused)
			{
				string sCommand = "play " + m_sMediaName;
				if (m_bRepeat)
				{
					sCommand += " REPEAT";
				}
				sCommand += " notify";
				SendCommand(sCommand);
				m_dtLastStarted = DateTime.Now;
			}
			System.Diagnostics.Debug.WriteLine("now at " + GetCurrentPosition() + " ms");
		}

		public int GetCurrentPosition()
		{
			if (m_bIsPlaying)
			{
				// Was experimenting with this but determined it was inaccurate for VBR files
				//StringBuilder sb = new StringBuilder(128);
				//SendCommand("status " + m_sMediaName + " position", sb, 128);
				//if (sb.Length > 0)
				//{
				//    int nMCIPosition = Convert.ToInt32(sb.ToString());
				//    return Convert.ToInt32(nMCIPosition / (double)m_nMCILength * m_nLength);
				//    //return Convert.ToInt32(nMCIPosition > m_nLength ? m_nLength : nMCIPosition);
				//}
				//else
				//{
				//    return 0;
				//}
				if (m_bIsPaused)
				{
					return m_nMillisecondsPlayed;
				}
				else
				{
					TimeSpan tsPlayed = DateTime.Now - m_dtLastStarted;
					return m_nMillisecondsPlayed + (int)tsPlayed.TotalMilliseconds;
				}
			}

			return 0;
		}

		public void SetVolume(int nVol)
		{
			SetVolume(nVol, true);
		}

		public int GetVolume()
		{
			return m_nUserSetVolume;
		}

		private void SetVolume(int nVol, bool bSaveVol)
		{
			SendCommand("setaudio " + m_sMediaName + " volume to " + nVol);
			SetBalance(m_nUserSetBalance, nVol);
			if (bSaveVol)
			{
				m_nUserSetVolume = nVol;
			}
		}

		public void SetBalance(int nBal)
		{
			SetBalance(nBal, m_nUserSetVolume);
		}

		public int GetBalance()
		{
			return m_nUserSetBalance;
		}

		private void SetBalance(int nBal, int nUserSetVolume)
		{
			m_nUserSetBalance = nBal;
			nBal -= 500;
			int nLeft = (int)((nBal < 0 ? 1000 : 1000 - nBal * 2) / 1000.0 * nUserSetVolume);
			int nRight = (int)((nBal < 0 ? 1000 + nBal * 2 : 1000) / 1000.0 * nUserSetVolume);
			SendCommand("setaudio " + m_sMediaName + " left volume to " + nLeft);
			SendCommand("setaudio " + m_sMediaName + " right volume to " + nRight);
		}

		protected virtual void OnError(MediaErrorEventArgs e)
		{
			if (Error != null)
			{
				Error(this, e);
			}
		}

		private void m_tmrFader_Tick(object sender, EventArgs e)
		{
			int nNewVolume;

			int nAdjustAmt = m_nUserSetVolume / 10;
			if (m_bFadeOut)
			{
				nNewVolume = m_nCurrentVolume - nAdjustAmt;
				if (nNewVolume <= 0)
				{
					nNewVolume = 0;
					m_tmrFader.Stop();
					DoPause();
				}
			}
			else
			{
				nNewVolume = m_nCurrentVolume + nAdjustAmt;
				if (nNewVolume >= m_nUserSetVolume)
				{
					nNewVolume = m_nUserSetVolume;
					m_tmrFader.Stop();
				}
			}

			m_nCurrentVolume = nNewVolume;
			SetVolume(m_nCurrentVolume, false);
		}

		#region IDisposable Members

		public void Dispose()
		{
			SendCommand("close " + m_sMediaName);

			Directory.SetCurrentDirectory(Program.WorkingDirectory);
			if (File.Exists(m_sTempFile))
			{
				File.Delete(m_sTempFile);
			}
		}

		#endregion

	}
}
