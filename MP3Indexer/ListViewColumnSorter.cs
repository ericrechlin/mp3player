using System.Collections;
using System.Windows.Forms;

namespace MP3Player
{
	/// <summary>
	/// This class is an implementation of the 'IComparer' interface.
	/// </summary>
	public class ListViewColumnSorter : IComparer
	{
		/// <summary>
		/// Specifies the column to be sorted
		/// </summary>
		private int m_nSortColumn;
		/// <summary>
		/// Specifies the order in which to sort (i.e. 'Ascending').
		/// </summary>
		private SortOrder m_nOrder;
		/// <summary>
		/// Case insensitive comparer object
		/// </summary>
		private CaseInsensitiveComparer m_oComparer;

		/// <summary>
		/// Class constructor.  Initializes various elements
		/// </summary>
		public ListViewColumnSorter()
		{
			// Initialize the column to '0'
			m_nSortColumn = 0;

			// Initialize the sort order to 'none'
			m_nOrder = SortOrder.None;

			// Initialize the CaseInsensitiveComparer object
			m_oComparer = new CaseInsensitiveComparer();
		}

		/// <summary>
		/// This method is inherited from the IComparer interface.  It compares the two objects passed using a case insensitive comparison.
		/// </summary>
		/// <param name="x">First object to be compared</param>
		/// <param name="y">Second object to be compared</param>
		/// <returns>The result of the comparison. "0" if equal, negative if 'x' is less than 'y' and positive if 'x' is greater than 'y'</returns>
		public int Compare(object x, object y)
		{
			int compareResult;
			ListViewItem listviewX, listviewY;

			// Cast the objects to be compared to ListViewItem objects
			listviewX = (ListViewItem)x;
			listviewY = (ListViewItem)y;

			if (m_nSortColumn == 3)
			{
				// Track
				TrackInfo tX = listviewX.Tag as TrackInfo;
				TrackInfo tY = listviewY.Tag as TrackInfo;
				int nX = 0;
				int nY = 0;
				int.TryParse(tX.Track.Split('/')[0], out nX);
				int.TryParse(tY.Track.Split('/')[0], out nY);
				compareResult = m_oComparer.Compare(nX, nY);
			}
			else if (m_nSortColumn == 4)
			{
				// Year
				TrackInfo tX = listviewX.Tag as TrackInfo;
				TrackInfo tY = listviewY.Tag as TrackInfo;
				compareResult = m_oComparer.Compare(tX.Year, tY.Year);
			}
			else if (m_nSortColumn == 5)
			{
				// Bitrate
				TrackInfo tX = listviewX.Tag as TrackInfo;
				TrackInfo tY = listviewY.Tag as TrackInfo;
				compareResult = m_oComparer.Compare(tX.BitRate, tY.BitRate);
			}
			else if (m_nSortColumn == 6)
			{
				// Time
				TrackInfo tX = listviewX.Tag as TrackInfo;
				TrackInfo tY = listviewY.Tag as TrackInfo;
				compareResult = m_oComparer.Compare(tX.Duration, tY.Duration);
			}
			else
			{
				// All other columns (Artist, Album, Title...)
				string sA = listviewX.SubItems[m_nSortColumn].Text;
				string sB = listviewY.SubItems[m_nSortColumn].Text;
				if (MediaUtil.Settings.IgnoreTheSort)
				{
					if (sA.ToUpper().StartsWith("THE "))
					{
						sA = sA.Substring(4);
					}
					if (sB.ToUpper().StartsWith("THE "))
					{
						sB = sB.Substring(4);
					}
				}
				compareResult = m_oComparer.Compare(sA, sB);
			}

			// Calculate correct return value based on object comparison
			if (m_nOrder == SortOrder.Ascending)
			{
				// Ascending sort is selected, return normal result of compare operation
				return compareResult;
			}
			else if (m_nOrder == SortOrder.Descending)
			{
				// Descending sort is selected, return negative result of compare operation
				return (-compareResult);
			}
			else
			{
				// Return '0' to indicate they are equal
				return 0;
			}
		}

		/// <summary>
		/// Gets or sets the number of the column to which to apply the sorting operation (Defaults to '0').
		/// </summary>
		public int SortColumn
		{
			set
			{
				m_nSortColumn = value;
			}
			get
			{
				return m_nSortColumn;
			}
		}

		/// <summary>
		/// Gets or sets the order of sorting to apply (for example, 'Ascending' or 'Descending').
		/// </summary>
		public SortOrder Order
		{
			set
			{
				m_nOrder = value;
			}
			get
			{
				return m_nOrder;
			}
		}

	}
}