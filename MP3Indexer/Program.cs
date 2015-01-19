using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MP3Player
{
	static class Program
	{
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main(string[] asArgs)
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new FrmMain(asArgs));
		}
	}
}