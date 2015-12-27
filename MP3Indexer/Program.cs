using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

namespace MP3Player
{
	static class Program
	{
		// Use the file path as the mutex name so multiple copies can be run if placed in different paths
		static Mutex mutex = new Mutex(true, System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName.Replace("\\", ":"));

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main(string[] asArgs)
		{
			MediaUtil.Settings.LoadSettings();
			if (!MediaUtil.Settings.SingleInstance || mutex.WaitOne(TimeSpan.Zero, true))
			{
				// Not already running or allow multiple instances, so start a new instance
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Application.Run(new FrmMain(asArgs));
				mutex.ReleaseMutex();
			}
			else
			{
				// Bring this window to the front of all open windows
				WindowsShell.PostMessage(
					(IntPtr)WindowsShell.HWND_BROADCAST,
					WindowsShell.WM_SHOWME,
					IntPtr.Zero,
					IntPtr.Zero);
			}
		}
	}
}