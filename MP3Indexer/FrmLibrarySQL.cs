using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MP3Player
{
	public partial class FrmLibrarySQL : Form
	{
		public FrmLibrarySQL()
		{
			InitializeComponent();

			this.Icon = FrmMain.ApplicationIcon;

			m_txtCondition.Text = FrmMain.FlaggedClause;

			using (DbDataReader reader = MediaLibrary.ExecuteReader("select name, sql from sqlite_master where type = 'table' and name <> 'sqlite_sequence'"))
			{
				while (reader.Read())
				{
					if (m_txtSchema.Text.Length > 0)
					{
						m_txtSchema.Text += "\r\n";
					}

					string sTableInfo = string.Empty;
					string[] asTableSchema = reader["sql"].ToString().Split('\n');
					foreach (string sTableSchema in asTableSchema)
					{
						if (sTableSchema.StartsWith("["))
						{
							if (sTableInfo.Length > 0)
							{
								sTableInfo += ", ";
							}

							sTableInfo += sTableSchema.Substring(1, sTableSchema.IndexOf(']') - 1);
						}
					}
					sTableInfo = reader["name"] + ": " + sTableInfo;
					m_txtSchema.Text += sTableInfo;
				}
			}
		}

		/// <summary>
		/// Runs the given SQL statement and displays the results.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void m_btnRunSQL_Click(object sender, EventArgs e)
		{
			m_lblResultsText.Visible = false;
			m_grdResults.Visible = false;

			try
			{
				DateTime dtStart = DateTime.Now;
				if (m_txtSQL.Text.StartsWith("select", StringComparison.CurrentCultureIgnoreCase))
				{
					m_grdResults.DataSource = MediaLibrary.ExecuteDataTable(m_txtSQL.Text);
					m_grdResults.Visible = true;
				}
				else
				{
					int n = MediaLibrary.ExecuteNonQuery(m_txtSQL.Text);
					m_lblResultsText.Visible = true;
					if (n == -1)
					{
						m_lblResultsText.Text = "Error in SQL statement";
					}
					else
					{
						m_lblResultsText.Text = "Ran SQL statement successfully.  " + n + " records affected.";
					}
				}
				TimeSpan tsRuntime = DateTime.Now - dtStart;
				m_lblTime.Text = tsRuntime.TotalSeconds.ToString("#.##0");
			}
			catch (Exception ex)
			{
				m_lblResultsText.Visible = true;
				m_lblResultsText.Text = "Error in SQL statement: " + ex.Message;
			}
		}

		private void m_btnSaveCondition_Click(object sender, EventArgs e)
		{
			FrmMain.FlaggedClause = m_txtCondition.Text;
		}

	}
}