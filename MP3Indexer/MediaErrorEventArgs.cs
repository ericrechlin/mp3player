using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;

namespace MP3Player
{
	public class MediaErrorEventArgs : EventArgs
	{
		private int m_nError = 0;
		private string m_sMessage = string.Empty;
		[DllImport("winmm.dll")]
		private static extern long mciGetErrorString(int nError, StringBuilder sbReturn, int nReturnLength);

		public MediaErrorEventArgs(int nError)
		{
			StringBuilder sb = new StringBuilder(256);
			mciGetErrorString(nError, sb, 256);
			m_sMessage = sb.ToString();
			m_nError = nError;
		}

		public int Error
		{
			get { return m_nError; }
		}

		public string Message
		{
			get { return m_sMessage; }
		}
	}
}
