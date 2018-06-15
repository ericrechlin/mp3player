using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Threading;
using System.Windows.Forms;

namespace MP3Player
{
	static class Program
	{
		// Use the file path as the mutex name so multiple copies can be run if placed in different paths.
		// It doesn't like backslashes for whatever reason so replace them with colons.
		static Mutex mutex = new Mutex(true, Process.GetCurrentProcess().MainModule.FileName.Replace("\\", ":"));
		public static string WorkingDirectory = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main(string[] asArgs)
		{
			// If we are running out of Program Files or some other directory where we aren't allowed to write, set the current 
			// directory to an appropriate folder in %APPDATA% so the configuration is properly saved.  Otherwise, set it to 
			// the directory with the .exe file and save the configuration there.
			bool bUseAppData = false;
			if ((Program.WorkingDirectory.ToUpper().StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles).ToUpper())) ||
				Program.WorkingDirectory.ToUpper().StartsWith(Environment.GetEnvironmentVariable("ProgramW6432").ToUpper()))
			{
				bUseAppData = true;
			}
			else
			{
				try
				{
					// Throws an exception if the user can't write to the path
					Directory.GetAccessControl(Program.WorkingDirectory);
				}
				catch (UnauthorizedAccessException)
				{
					bUseAppData = true;
				}
			}

			if (bUseAppData)
			{
				// Make folder for storing app data if it doesn't exist and switch to it
				Program.WorkingDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MP3 Player");
				if (!Directory.Exists(Program.WorkingDirectory))
				{
					Directory.CreateDirectory(Program.WorkingDirectory);
				}
			}

			Directory.SetCurrentDirectory(Program.WorkingDirectory);

			// Ensure we have a database
			string sDatabaseFile = "music.db";
			if (!File.Exists(sDatabaseFile))
			{
				// Grab a blank database from the embedded resource
				Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("MP3Player." + sDatabaseFile);
				BinaryReader reader = new BinaryReader(stream);
				byte[] buffer = reader.ReadBytes((int)stream.Length);
				reader.Close();
				using (FileStream output = new FileStream(sDatabaseFile, FileMode.Create))
				{
					output.Write(buffer, 0, buffer.Length);
				}
			}

			MediaUtil.Settings.LoadSettings();

			if (!MediaUtil.Settings.SingleInstance || mutex.WaitOne(TimeSpan.Zero, true))
			{
				// Not already running or allow multiple instances, so start a new instance
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Application.Run(new FrmMain(asArgs));
				if (MediaUtil.Settings.SingleInstance)
				{
					mutex.ReleaseMutex();
				}
			}
			else
			{
				// Handle parameters being passed to an existing instance
				if (asArgs.Length > 0)
				{
					// Put one argument (each should be a file) per line
					string sArgs = string.Join("\n", asArgs);
					foreach (Process pList in Process.GetProcesses())
					{
						// Find the instance that is already running
						if (pList.ProcessName == ("MP3Player") && pList.MainModule.FileName == Process.GetCurrentProcess().MainModule.FileName)
						{
							IntPtr hWnd = pList.MainWindowHandle;
							if (hWnd != IntPtr.Zero)
							{
								// Prepare the IPC struct with the data to be sent.
								WindowsShell.IPCStruct myStruct;
								myStruct.Message = sArgs;

								// Marshal the managed struct to a native block of memory.
								int nStructSize = Marshal.SizeOf(myStruct);
								IntPtr pMyStruct = Marshal.AllocHGlobal(nStructSize);
								Marshal.StructureToPtr(myStruct, pMyStruct, true);

								// Prepare the COPYDATASTRUCT struct for sending.
								WindowsShell.COPYDATASTRUCT cds = new WindowsShell.COPYDATASTRUCT();
								cds.cbData = nStructSize;
								cds.lpData = pMyStruct;

								// Send the parameters to the running instance
								WindowsShell.SendMessage(hWnd, WindowsShell.WM_COPYDATA, IntPtr.Zero, ref cds);
							}
						}
					}
				}

				// Bring the window to the front of all open windows
				WindowsShell.PostMessage(
					(IntPtr)WindowsShell.HWND_BROADCAST,
					WindowsShell.WM_SHOWME,
					IntPtr.Zero,
					IntPtr.Zero);
			}
		}
	}
}