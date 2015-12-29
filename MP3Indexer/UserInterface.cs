using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace MP3Player
{
	public enum TextStyle
	{
		Normal,
		Glowing
	}

	public static class Glass
	{
		[DllImport("dwmapi.dll")]
		private static extern void DwmIsCompositionEnabled(ref bool pfEnabled);
		[DllImport("dwmapi.dll")]
		private static extern void DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS pMargins);
		[DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
		private static extern IntPtr CreateCompatibleDC(IntPtr hDC);
		[DllImport("gdi32.dll", ExactSpelling = true)]
		private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
		[DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
		private static extern bool DeleteObject(IntPtr hObject);
		[DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
		private static extern bool DeleteDC(IntPtr hdc);
		[DllImport("gdi32.dll")]
		private static extern bool BitBlt(IntPtr hdc, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, uint dwRop);
		[DllImport("UxTheme.dll", CharSet = CharSet.Unicode)]
		private static extern int DrawThemeTextEx(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, string text, int iCharCount, int dwFlags, ref RECT pRect, ref DTTOPTS pOptions);
		[DllImport("gdi32.dll")]
		static extern IntPtr CreateDIBSection(IntPtr hdc, [In] ref BITMAPINFO pbmi, uint iUsage, out IntPtr ppvBits, IntPtr hSection, uint dwOffset);

		[StructLayout(LayoutKind.Sequential)]
		private struct DTTOPTS
		{
			public int dwSize;
			public int dwFlags;
			public int crText;
			public int crBorder;
			public int crShadow;
			public int iTextShadowType;
			public POINT ptShadowOffset;
			public int iBorderSize;
			public int iFontPropId;
			public int iColorPropId;
			public int iStateId;
			public bool fApplyOverlay;
			public int iGlowSize;
			public int pfnDrawTextCallback;
			public IntPtr lParam;
		}

		private const int DTT_COMPOSITED = 8192;
		private const int DTT_GLOWSIZE = 2048;
		private const int DTT_TEXTCOLOR = 1;

		[StructLayout(LayoutKind.Sequential)]
		private struct POINT
		{
			public POINT(int x, int y)
			{
				this.x = x;
				this.y = y;
			}

			public int x;
			public int y;
		}

		[StructLayout(LayoutKind.Sequential)]
		private class BITMAPINFO
		{
			public int biSize;
			public int biWidth;
			public int biHeight;
			public short biPlanes;
			public short biBitCount;
			public int biCompression;
			public int biSizeImage;
			public int biXPelsPerMeter;
			public int biYPelsPerMeter;
			public int biClrUsed;
			public int biClrImportant;
			public byte bmiColors_rgbBlue;
			public byte bmiColors_rgbGreen;
			public byte bmiColors_rgbRed;
			public byte bmiColors_rgbReserved;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct MARGINS
		{
			public int left, right, top, bottom;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct RECT
		{
			public int Left;
			public int Top;
			public int Right;
			public int Bottom;

			public RECT(int left, int top, int right, int bottom)
			{
				Left = left;
				Top = top;
				Right = right;
				Bottom = bottom;
			}

			public RECT(Rectangle rectangle)
			{
				Left = rectangle.X;
				Top = rectangle.Y;
				Right = rectangle.Right;
				Bottom = rectangle.Bottom;
			}

			public Rectangle ToRectangle()
			{
				return new Rectangle(Left, Top, Right - Left, Bottom - Top);
			}

			public override string ToString()
			{
				return "Left: " + Left + ", " + "Top: " + Top + ", Right: " + Right + ", Bottom: " + Bottom;
			}
		}
		public static bool IsCompositionEnabled
		{
			get
			{
				if (Environment.OSVersion.Version.Major < 6)
					return false;

				bool compositionEnabled = false;
				DwmIsCompositionEnabled(ref compositionEnabled);
				return compositionEnabled;
			}
		}

		public static void ExtendGlassIntoClientArea(Form form, int leftMargin, int topMargin, int rightMargin, int bottomMargin)
		{
			MARGINS m = new MARGINS();
			m.left = leftMargin;
			m.right = rightMargin;
			m.top = topMargin;
			m.bottom = bottomMargin;

			DwmExtendFrameIntoClientArea(form.Handle, ref m);
		}

		public static void DrawText(Graphics graphics, string text, Font font, Rectangle bounds, Color color, TextFormatFlags flags)
		{
			DrawText(graphics, text, font, bounds, color, flags, TextStyle.Normal);
		}

		public static IntPtr GetDib(Image img)
		{
			Graphics graphics = Graphics.FromImage(img);
			IntPtr primaryHdc = graphics.GetHdc();

			// Create a memory DC so we can work offscreen
			IntPtr memoryHdc = CreateCompatibleDC(primaryHdc);

			// Create a device-independent bitmap and select it into our DC
			BITMAPINFO info = new BITMAPINFO();
			info.biSize = Marshal.SizeOf(info);
			info.biWidth = img.Width;
			info.biHeight = -img.Height;
			info.biPlanes = 1;
			info.biBitCount = 32;
			info.biCompression = 0; // BI_RGB
			IntPtr ppvBits;
			IntPtr dib = CreateDIBSection(primaryHdc, ref info, 0, out ppvBits, IntPtr.Zero, 0);
			return dib;
		}

		public static void DrawText(Graphics graphics, string text, Font font, Rectangle bounds, Color color, TextFormatFlags flags, TextStyle textStyle)
		{
			IntPtr primaryHdc = graphics.GetHdc();

			// Create a memory DC so we can work offscreen
			IntPtr memoryHdc = CreateCompatibleDC(primaryHdc);

			// Create a device-independent bitmap and select it into our DC
			BITMAPINFO info = new BITMAPINFO();
			info.biSize = Marshal.SizeOf(info);
			info.biWidth = bounds.Width;
			info.biHeight = -bounds.Height;
			info.biPlanes = 1;
			info.biBitCount = 32;
			info.biCompression = 0; // BI_RGB
			IntPtr ppvBits;
			IntPtr dib = CreateDIBSection(primaryHdc, ref info, 0, out ppvBits, IntPtr.Zero, 0);
			SelectObject(memoryHdc, dib);

			// Create and select font
			IntPtr fontHandle = font.ToHfont();
			SelectObject(memoryHdc, fontHandle);

			// Draw glowing text
			System.Windows.Forms.VisualStyles.VisualStyleRenderer renderer = new System.Windows.Forms.VisualStyles.VisualStyleRenderer(System.Windows.Forms.VisualStyles.VisualStyleElement.Window.Caption.Active);
			DTTOPTS dttOpts = new DTTOPTS();
			dttOpts.dwSize = Marshal.SizeOf(typeof(DTTOPTS));

			if (textStyle == TextStyle.Glowing)
			{
				dttOpts.dwFlags = DTT_COMPOSITED | DTT_GLOWSIZE | DTT_TEXTCOLOR;
			}
			else
			{
				dttOpts.dwFlags = DTT_COMPOSITED | DTT_TEXTCOLOR;
			}
			dttOpts.crText = ColorTranslator.ToWin32(color);
			dttOpts.iGlowSize = 8; // This is about the size Microsoft Word 2007 uses
			RECT textBounds = new RECT(0, 0, bounds.Right - bounds.Left, bounds.Bottom - bounds.Top);
			DrawThemeTextEx(renderer.Handle, memoryHdc, 0, 0, text, -1, (int)flags, ref textBounds, ref dttOpts);

			// Copy to foreground
			const int SRCCOPY = 0x00CC0020;
			BitBlt(primaryHdc, bounds.Left, bounds.Top, bounds.Width, bounds.Height, memoryHdc, 0, 0, SRCCOPY);

			// Clean up
			DeleteObject(fontHandle);
			DeleteObject(dib);
			DeleteDC(memoryHdc);

			graphics.ReleaseHdc(primaryHdc);
		}
	}

	public static class WindowsShell
	{
		public static int MOD_ALT = 0x1;
		public static int MOD_CONTROL = 0x2;
		public static int MOD_SHIFT = 0x4;
		public static int MOD_WIN = 0x8;
		public static int WM_HOTKEY = 0x312;
		//public static int WM_DWMSENDICONICTHUMBNAIL = 0x323;
		public static int HWND_BROADCAST = 0xffff;
		public static readonly int WM_SHOWME = RegisterWindowMessage("WM_SHOWME");

		[DllImport("user32.dll")]
		private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vlc);

		[DllImport("user32.dll")]
		private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

		[DllImport("user32.dll")]
		public static extern bool PostMessage(IntPtr hwnd, int msg, IntPtr wparam, IntPtr lparam);

		[DllImport("user32.dll")]
		public static extern int RegisterWindowMessage(string message);

		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern IntPtr GetForegroundWindow();

		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int GetWindowThreadProcessId(IntPtr handle, out int processId);

		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		public static extern int SendMessage(IntPtr hwnd, int wMsg, IntPtr wParam, ref COPYDATASTRUCT lParam);

		public const int WM_COPYDATA = 0x4a;

		/// <summary>
		/// The COPYDATASTRUCT structure contains data to be passed to another 
		/// application by the WM_COPYDATA message. 
		/// </summary>
		[StructLayout(LayoutKind.Sequential)]
		public struct COPYDATASTRUCT
		{
			public IntPtr dwData;
			public int cbData;
			public IntPtr lpData;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct IPCStruct
		{
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 65000)]
			public string Message;
		}

		/// <summary>
		/// Returns whether one of the windows in this application is currently the focused window in the system.
		/// </summary>
		/// <returns></returns>
		public static bool ApplicationIsActivated()
		{
			IntPtr nActivatedHandle = GetForegroundWindow();
			if (nActivatedHandle == IntPtr.Zero)
			{
				// No window is currently activated
				return false;
			}

			int nProcId = System.Diagnostics.Process.GetCurrentProcess().Id;
			int nActiveProcId;
			GetWindowThreadProcessId(nActivatedHandle, out nActiveProcId);

			return nActiveProcId == nProcId;
		}

		private static int keyId;
		public static void RegisterHotKey(Form f, Keys key)
		{
			int modifiers = 0;

			if ((key & Keys.Alt) == Keys.Alt)
				modifiers = modifiers | WindowsShell.MOD_ALT;

			if ((key & Keys.Control) == Keys.Control)
				modifiers = modifiers | WindowsShell.MOD_CONTROL;

			if ((key & Keys.Shift) == Keys.Shift)
				modifiers = modifiers | WindowsShell.MOD_SHIFT;

			Keys k = key & ~Keys.Control & ~Keys.Shift & ~Keys.Alt;
			keyId = f.GetHashCode(); // this should be a key unique ID, modify this if you want more than one hotkey
			RegisterHotKey((IntPtr)f.Handle, keyId, (int)modifiers, (int)k);
		}

		public static void UnregisterHotKey(Form f)
		{
			try
			{
				UnregisterHotKey(f.Handle, keyId); // modify this if you want more than one hotkey
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}
	}

	public static class FileSystem
	{
		[StructLayout(LayoutKind.Sequential, CharSet=CharSet.Auto, Pack=1)]
		private struct SHFILEOPSTRUCT
		{
				public IntPtr hwnd;
				[MarshalAs(UnmanagedType.U4)] public int wFunc;
				public string pFrom;
				public string pTo;
				public short fFlags;
				[MarshalAs(UnmanagedType.Bool)] public bool fAnyOperationsAborted;
				public IntPtr hNameMappings;
				public string lpszProgressTitle;
		}

		[DllImport("shell32.dll", CharSet=CharSet.Auto)]
		private static extern int SHFileOperation(ref SHFILEOPSTRUCT FileOp);

		private const int FO_DELETE = 3;
		private const int FOF_ALLOWUNDO = 0x40;
		private const int FOF_NOCONFIRMATION = 0x10; // Don't prompt the user

		public static void RecycleFile(string sFilename)
		{
			SHFILEOPSTRUCT shf = new SHFILEOPSTRUCT();
			shf.wFunc = FO_DELETE;
			shf.fFlags = FOF_ALLOWUNDO | FOF_NOCONFIRMATION;
			shf.pFrom = sFilename + '\0' + '\0';
			SHFileOperation(ref shf);
		}
	}

}

