namespace MP3Player
{
	partial class FrmLibrarySQL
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
			this.m_grdResults = new System.Windows.Forms.DataGridView();
			this.m_txtSQL = new System.Windows.Forms.TextBox();
			this.m_lblResults = new System.Windows.Forms.Label();
			this.m_lblSQL = new System.Windows.Forms.Label();
			this.m_btnRunSQL = new System.Windows.Forms.Button();
			this.m_lblResultsText = new System.Windows.Forms.Label();
			this.m_lblSchema = new System.Windows.Forms.Label();
			this.m_txtSchema = new System.Windows.Forms.TextBox();
			this.m_lblCondition = new System.Windows.Forms.Label();
			this.m_txtCondition = new System.Windows.Forms.TextBox();
			this.m_btnSaveCondition = new System.Windows.Forms.Button();
			this.m_lblTime = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.m_grdResults)).BeginInit();
			this.SuspendLayout();
			// 
			// m_grdResults
			// 
			this.m_grdResults.AllowUserToAddRows = false;
			this.m_grdResults.AllowUserToDeleteRows = false;
			this.m_grdResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
						| System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_grdResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.m_grdResults.Location = new System.Drawing.Point(58, 198);
			this.m_grdResults.Name = "m_grdResults";
			this.m_grdResults.Size = new System.Drawing.Size(716, 210);
			this.m_grdResults.TabIndex = 6;
			this.m_grdResults.Visible = false;
			// 
			// m_txtSQL
			// 
			this.m_txtSQL.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtSQL.Location = new System.Drawing.Point(58, 96);
			this.m_txtSQL.Multiline = true;
			this.m_txtSQL.Name = "m_txtSQL";
			this.m_txtSQL.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.m_txtSQL.Size = new System.Drawing.Size(635, 96);
			this.m_txtSQL.TabIndex = 3;
			// 
			// m_lblResults
			// 
			this.m_lblResults.AutoSize = true;
			this.m_lblResults.Location = new System.Drawing.Point(3, 198);
			this.m_lblResults.Name = "m_lblResults";
			this.m_lblResults.Size = new System.Drawing.Size(45, 13);
			this.m_lblResults.TabIndex = 5;
			this.m_lblResults.Text = "Results:";
			// 
			// m_lblSQL
			// 
			this.m_lblSQL.AutoSize = true;
			this.m_lblSQL.Location = new System.Drawing.Point(3, 99);
			this.m_lblSQL.Name = "m_lblSQL";
			this.m_lblSQL.Size = new System.Drawing.Size(31, 13);
			this.m_lblSQL.TabIndex = 2;
			this.m_lblSQL.Text = "SQL:";
			// 
			// m_btnRunSQL
			// 
			this.m_btnRunSQL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnRunSQL.Location = new System.Drawing.Point(699, 99);
			this.m_btnRunSQL.Name = "m_btnRunSQL";
			this.m_btnRunSQL.Size = new System.Drawing.Size(75, 23);
			this.m_btnRunSQL.TabIndex = 4;
			this.m_btnRunSQL.Text = "Run SQL";
			this.m_btnRunSQL.UseVisualStyleBackColor = true;
			this.m_btnRunSQL.Click += new System.EventHandler(this.m_btnRunSQL_Click);
			// 
			// m_lblResultsText
			// 
			this.m_lblResultsText.AutoSize = true;
			this.m_lblResultsText.Location = new System.Drawing.Point(58, 198);
			this.m_lblResultsText.Name = "m_lblResultsText";
			this.m_lblResultsText.Size = new System.Drawing.Size(0, 13);
			this.m_lblResultsText.TabIndex = 7;
			// 
			// m_lblSchema
			// 
			this.m_lblSchema.AutoSize = true;
			this.m_lblSchema.Location = new System.Drawing.Point(3, 9);
			this.m_lblSchema.Name = "m_lblSchema";
			this.m_lblSchema.Size = new System.Drawing.Size(49, 13);
			this.m_lblSchema.TabIndex = 0;
			this.m_lblSchema.Text = "Schema:";
			// 
			// m_txtSchema
			// 
			this.m_txtSchema.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtSchema.Location = new System.Drawing.Point(58, 6);
			this.m_txtSchema.Multiline = true;
			this.m_txtSchema.Name = "m_txtSchema";
			this.m_txtSchema.ReadOnly = true;
			this.m_txtSchema.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.m_txtSchema.Size = new System.Drawing.Size(635, 84);
			this.m_txtSchema.TabIndex = 1;
			this.m_txtSchema.TabStop = false;
			// 
			// m_lblCondition
			// 
			this.m_lblCondition.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_lblCondition.AutoSize = true;
			this.m_lblCondition.Location = new System.Drawing.Point(3, 420);
			this.m_lblCondition.Name = "m_lblCondition";
			this.m_lblCondition.Size = new System.Drawing.Size(190, 13);
			this.m_lblCondition.TabIndex = 8;
			this.m_lblCondition.Text = "Condition to color library search results:";
			// 
			// m_txtCondition
			// 
			this.m_txtCondition.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtCondition.Location = new System.Drawing.Point(199, 417);
			this.m_txtCondition.Name = "m_txtCondition";
			this.m_txtCondition.Size = new System.Drawing.Size(461, 20);
			this.m_txtCondition.TabIndex = 9;
			// 
			// m_btnSaveCondition
			// 
			this.m_btnSaveCondition.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnSaveCondition.Location = new System.Drawing.Point(666, 417);
			this.m_btnSaveCondition.Name = "m_btnSaveCondition";
			this.m_btnSaveCondition.Size = new System.Drawing.Size(108, 20);
			this.m_btnSaveCondition.TabIndex = 10;
			this.m_btnSaveCondition.Text = "Save Condition";
			this.m_btnSaveCondition.UseVisualStyleBackColor = true;
			this.m_btnSaveCondition.Click += new System.EventHandler(this.m_btnSaveCondition_Click);
			// 
			// m_lblTime
			// 
			this.m_lblTime.AutoSize = true;
			this.m_lblTime.Location = new System.Drawing.Point(699, 136);
			this.m_lblTime.Name = "m_lblTime";
			this.m_lblTime.Size = new System.Drawing.Size(0, 13);
			this.m_lblTime.TabIndex = 11;
			// 
			// FrmLibrarySQL
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.ClientSize = new System.Drawing.Size(784, 442);
			this.Controls.Add(this.m_lblTime);
			this.Controls.Add(this.m_btnSaveCondition);
			this.Controls.Add(this.m_txtCondition);
			this.Controls.Add(this.m_lblCondition);
			this.Controls.Add(this.m_grdResults);
			this.Controls.Add(this.m_txtSchema);
			this.Controls.Add(this.m_txtSQL);
			this.Controls.Add(this.m_lblResults);
			this.Controls.Add(this.m_lblSchema);
			this.Controls.Add(this.m_lblSQL);
			this.Controls.Add(this.m_btnRunSQL);
			this.Controls.Add(this.m_lblResultsText);
			this.MinimizeBox = false;
			this.Name = "FrmLibrarySQL";
			this.Text = "Library SQL Maintenance";
			((System.ComponentModel.ISupportInitialize)(this.m_grdResults)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DataGridView m_grdResults;
		private System.Windows.Forms.TextBox m_txtSQL;
		private System.Windows.Forms.Label m_lblResults;
		private System.Windows.Forms.Label m_lblSQL;
		private System.Windows.Forms.Button m_btnRunSQL;
		private System.Windows.Forms.Label m_lblResultsText;
		private System.Windows.Forms.Label m_lblSchema;
		private System.Windows.Forms.TextBox m_txtSchema;
		private System.Windows.Forms.Label m_lblCondition;
		private System.Windows.Forms.TextBox m_txtCondition;
		private System.Windows.Forms.Button m_btnSaveCondition;
		private System.Windows.Forms.Label m_lblTime;
	}
}