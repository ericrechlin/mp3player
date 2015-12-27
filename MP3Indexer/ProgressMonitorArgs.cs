using System;
using System.Collections.Generic;
using System.Text;

namespace MP3Player
{
	public class ProgressMonitorArgs : EventArgs
	{
		public int Total;
		public int Current;
		public string Status;

		public ProgressMonitorArgs(int nTotal, int nCurrent, string sStatus)
		{
			this.Total = nTotal;
			this.Current = nCurrent;
			this.Status = sStatus;
		}
	}

	public interface IProgressMonitor
	{
		void ShowProgress(object sender, ProgressMonitorArgs e);
	}
}
