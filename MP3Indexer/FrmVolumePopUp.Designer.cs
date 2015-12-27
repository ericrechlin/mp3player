namespace MP3Player
{
	partial class FrmVolumePopUp
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.m_trkVolume = new System.Windows.Forms.TrackBar();
			this.m_chkMute = new System.Windows.Forms.CheckBox();
			((System.ComponentModel.ISupportInitialize)(this.m_trkVolume)).BeginInit();
			this.SuspendLayout();
			// 
			// m_trkVolume
			// 
			this.m_trkVolume.LargeChange = 100;
			this.m_trkVolume.Location = new System.Drawing.Point(0, 0);
			this.m_trkVolume.Maximum = 1000;
			this.m_trkVolume.Name = "m_trkVolume";
			this.m_trkVolume.Size = new System.Drawing.Size(104, 45);
			this.m_trkVolume.SmallChange = 10;
			this.m_trkVolume.TabIndex = 0;
			this.m_trkVolume.TickFrequency = 50;
			this.m_trkVolume.Scroll += new System.EventHandler(this.m_trkVolume_Scroll);
			this.m_trkVolume.MouseDown += new System.Windows.Forms.MouseEventHandler(this.m_trkVolume_MouseDown);
			// 
			// m_chkMute
			// 
			this.m_chkMute.AutoSize = true;
			this.m_chkMute.Location = new System.Drawing.Point(110, 6);
			this.m_chkMute.Name = "m_chkMute";
			this.m_chkMute.Size = new System.Drawing.Size(50, 17);
			this.m_chkMute.TabIndex = 1;
			this.m_chkMute.Text = "Mute";
			this.m_chkMute.UseVisualStyleBackColor = false;
			this.m_chkMute.CheckedChanged += new System.EventHandler(this.m_chkMute_CheckedChanged);
			// 
			// FrmVolumePopUp
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.ClientSize = new System.Drawing.Size(162, 30);
			this.ControlBox = false;
			this.Controls.Add(this.m_chkMute);
			this.Controls.Add(this.m_trkVolume);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "FrmVolumePopUp";
			this.ShowInTaskbar = false;
			this.Deactivate += new System.EventHandler(this.FrmVolumePopUp_Deactivate);
			((System.ComponentModel.ISupportInitialize)(this.m_trkVolume)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TrackBar m_trkVolume;
		private System.Windows.Forms.CheckBox m_chkMute;
	}
}