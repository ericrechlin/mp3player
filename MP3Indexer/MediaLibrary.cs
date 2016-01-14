using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SQLite;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Data.Common;

namespace MP3Player
{
	public class MediaLibrary
	{
		//string static m_sMySQLConString = "Dsn=PatentDatabase;description=MySQL on localhost;server=localhost;uid=root;database=music;port=3306;Option=1048576";
		//private static OdbcConnection m_connection = new OdbcConnection(m_sMySQLConString);
		private static SQLiteConnection m_connection = new SQLiteConnection("Data Source=music.db");
		private static List<string> m_asErrors = new List<string>();

		public static SQLiteConnection Database
		{
			get
			{
				if (m_connection.State != ConnectionState.Open)
				{
					Directory.SetCurrentDirectory(Program.WorkingDirectory);
					m_connection.Open();
				}
				return m_connection;
			}
		}

		public static List<string> Errors
		{
			get
			{
				return m_asErrors;
			}
		}

		/// <summary>
		/// Returns whether the given file is already in the music library.
		/// </summary>
		/// <param name="sFile"></param>
		/// <returns></returns>
		public static bool IsFileInLibrary(string sFile)
		{
			string sSQL = "select FILENAME from TRACKS where FILENAME = " + FormatSQL(sFile);

			using (DbDataReader reader = ExecuteReader(sSQL))
			{
				if (reader.Read())
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Adds the given file to the media library.  No validation of duplication is performed unless requested.
		/// </summary>
		/// <param name="sFile"></param>
		/// <param name="bValidate"></param>
		/// <param name="bForceHashRecalc"></param>
		public static bool AddFileToLibrary(string sFile, bool bValidate, bool bForceHashRecalc)
		{
			try
			{
				string sSQL;
				TrackInfo t;

				if (bValidate)
				{
					if (MediaLibrary.IsFileInLibrary(sFile))
					{
						// Don't reload hash for existing files unless we have to
						t = MediaUtil.GetTrackInfoForFile(sFile, false, bForceHashRecalc);

						if (t.Error.Length > 0)
						{
							return false;
						}

						sSQL = "update TRACKS set ARTIST = " + FormatSQL(t.Artist) + ", TITLE = " + FormatSQL(t.Title) + ", ALBUM = " + FormatSQL(t.Album) + ", TRACK = " +
							FormatSQL(t.Track) + ", YEAR = " + FormatSQL(t.Year) + ", GENRE = " + FormatSQL(t.Genre) + ", DURATION = " + FormatSQL(t.Duration) + ", BITRATE = " +
							FormatSQL(t.BitRate) + ", HASH = " + FormatSQL(t.Hash) + " where FILENAME = "  + FormatSQL(sFile);
						ExecuteNonQuery(sSQL);
						return true;
					}
				}

				t = MediaUtil.GetTrackInfoForFile(sFile, false, true);

				if (t.Error.Length > 0)
				{
					return false;
				}

				sSQL = "insert into TRACKS (" +
					"ARTIST, TITLE, ALBUM, TRACK, YEAR, GENRE, DURATION, BITRATE, FILENAME, HASH) values (" +
					FormatSQL(t.Artist) + ", " + FormatSQL(t.Title) + ", " + FormatSQL(t.Album) + ", " + FormatSQL(t.Track) + ", " + FormatSQL(t.Year) + ", " +
					FormatSQL(t.Genre) + ", " + FormatSQL(t.Duration) + ", " + FormatSQL(t.BitRate) + ", " + FormatSQL(sFile) + ", " + FormatSQL(t.Hash) + ")";

				ExecuteNonQuery(sSQL);
			}
			catch (Exception ex)
			{
				m_asErrors.Add(ex.Message);
			}

			return true;
		}

		/// <summary>
		/// Build the WHERE clause for the SELECT statement for querying the library.
		/// Quotes (") delimit strings, but they are ignored if they are inside a word
		/// </summary>
		/// <param name="sSearchText"></param>
		/// <returns></returns>
		public static string BuildQueryString(string sSearchText, SearchFields fields)
		{
			string sWhereClause = string.Empty;
			List<string> asTerms = new List<string>();
			string sTerm = string.Empty;
			bool bInTerm = false;

			char[] acLetters = sSearchText.ToCharArray();
			foreach (char cLetter in acLetters)
			{
				if (cLetter == '"')
				{
					// Found a quote, so add what we have so far if we have something
					if (sTerm.Length > 0)
					{
						asTerms.Add(sTerm);
						sTerm = string.Empty;
					}

					if (bInTerm)
					{
						// Inside a quoted string, so end it
						bInTerm = false;
					}
					else
					{
						// Not inside a quoted string, so start one
						bInTerm = true;
					}
				}
				else if (cLetter == ' ')
				{
					// Found a space, so we may have ended a term
					if (bInTerm)
					{
						// We're inside a quoted string, so keep the space and keep going
						sTerm += cLetter;
					}
					else
					{
						// Not inside a quoted string
						if (sTerm.Length > 0)
						{
							// A term has ended.  Add it and keep going.
							asTerms.Add(sTerm);
							sTerm = string.Empty;
						}
					}
				}
				else
				{
					// Still inside a term, so add the character.
					sTerm += cLetter;
				}
			}

			// Add the last term
			if (sTerm.Length > 0)
			{
				asTerms.Add(sTerm);
			}

			StringBuilder sbWhereClause = new StringBuilder();
			foreach (string sItem in asTerms)
			{
				// Each term is required to be somewhere
				if (sbWhereClause.Length > 0)
				{
					sbWhereClause.Append(") and (");
				}

				// But the term only has to match at least one of the fields requseted to search
				StringBuilder sbInnerClause = new StringBuilder();
				if ((fields & SearchFields.Title) != SearchFields.None)
				{
					sbInnerClause.Append("TITLE like " + MediaLibrary.FormatSQL(sItem, true));
				}

				if ((fields & SearchFields.Artist) != SearchFields.None)
				{
					if (sbInnerClause.Length > 0)
					{
						sbInnerClause.Append(" or ");
					}

					sbInnerClause.Append("ARTIST like " + MediaLibrary.FormatSQL(sItem, true));
				}

				if ((fields & SearchFields.Album) != SearchFields.None)
				{
					if (sbInnerClause.Length > 0)
					{
						sbInnerClause.Append(" or ");
					}

					sbInnerClause.Append("ALBUM like " + MediaLibrary.FormatSQL(sItem, true));
				}

				if ((fields & SearchFields.AlbumArtist) != SearchFields.None)
				{
					if (sbInnerClause.Length > 0)
					{
						sbInnerClause.Append(" or ");
					}

					sbInnerClause.Append("ALBUMARTIST like " + MediaLibrary.FormatSQL(sItem, true));
				}

				if ((fields & SearchFields.Year) != SearchFields.None)
				{
					if (sbInnerClause.Length > 0)
					{
						sbInnerClause.Append(" or ");
					}

					sbInnerClause.Append("YEAR like " + MediaLibrary.FormatSQL(sItem, true));
				}

				if ((fields & SearchFields.Genre) != SearchFields.None)
				{
					if (sbInnerClause.Length > 0)
					{
						sbInnerClause.Append(" or ");
					}

					sbInnerClause.Append("GENRE like " + MediaLibrary.FormatSQL(sItem, true));
				}

				if ((fields & SearchFields.Filename) != SearchFields.None)
				{
					if (sbInnerClause.Length > 0)
					{
						sbInnerClause.Append(" or ");
					}

					sbInnerClause.Append("FILENAME like " + MediaLibrary.FormatSQL(sItem, true));
				}

				sbWhereClause.Append(sbInnerClause.ToString());
			}

			if (sbWhereClause.Length > 0)
			{
				sWhereClause = "where (" + sbWhereClause.ToString() + ")";
			}

			return sWhereClause;
		}

		/// <summary>
		/// Checks all files in the library, removing any that are missing, and optionally refreshing the tags.
		/// </summary>
		/// <param name="bRefreshTags"></param>
		public static void RemoveMissing(bool bRefreshTags)
		{
			RemoveMissing(bRefreshTags, string.Empty);
		}

		/// <summary>
		/// Checks all files in the library matching a given path, removing any that are missing, and optionally refreshing the tags.
		/// </summary>
		/// <param name="bRefreshTags"></param>
		/// <param name="sPath"></param>
		public static void RemoveMissing(bool bRefreshTags, string sPath)
		{
			string sSQL = "select FILENAME from TRACKS";

			if (!string.IsNullOrEmpty(sPath))
			{
				sSQL += " where FILENAME like " + FormatSQL(sPath, true);
			}

			try
			{
				using (DbDataReader reader = ExecuteReader(sSQL))
				{
					while (reader.Read())
					{
						string sFile = reader["FILENAME"].ToString();
						if (!File.Exists(sFile))
						{
							sSQL = "delete from TRACKS where FILENAME = " + FormatSQL(sFile);
							ExecuteNonQuery(sSQL);
						}
						else if (bRefreshTags)
						{
							TrackInfo t = MediaUtil.GetTrackInfoForFile(sFile);
							if (t.Error.Length > 0)
							{
								continue;
							}
							UpdateTrackInfo(t);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		/// <summary>
		/// Refreshes the tags of all files in the library that aren't in a search path.  These are additional files added manually.
		/// </summary>
		/// <param name="sFile"></param>
		public static void RefreshTagsAndRemoveMissingAdditionalTracks()
		{
			string sSQL = "select T.FILENAME from TRACKS T left outer join PATHS P on T.FILENAME like P.PATH || '%' where P.PATH is null";

			try
			{
				using (DbDataReader reader = ExecuteReader(sSQL))
				{
					while (reader.Read())
					{
						string sFile = reader["FILENAME"].ToString();
						if (File.Exists(sFile))
						{
							TrackInfo t = MediaUtil.GetTrackInfoForFile(sFile);
							if (t.Error.Length > 0)
							{
								continue;
							}
							UpdateTrackInfo(t);
						}
						else
						{
							sSQL = "delete from TRACKS where FILENAME = " + FormatSQL(sFile);
							ExecuteNonQuery(sSQL);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		/// <summary>
		/// Adds the given path to the library, searching all subfolders for files.
		/// </summary>
		/// <param name="sPath"></param>
		/// <param name="bForceHashRecalc"></param>
		public static void AddPathToLibrary(IProgressMonitor userInterface, string sPath, bool bForceHashRecalc)
		{
			int nCount = 0;
			bool bValidate = false;

			// If sPath exists in library, validate duplicates
			string sSQL = "select FILENAME from TRACKS where FILENAME like " + FormatSQL(sPath, true);
			try
			{
				using (DbDataReader reader = ExecuteReader(sSQL))
				{
					if (reader.Read())
					{
						bValidate = true;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}

			DateTime dtStart = DateTime.Now;
			string[] asFiles = Directory.GetFiles(sPath, "*.mp3", SearchOption.AllDirectories);
			System.Diagnostics.Debug.WriteLine("Loading records took " + (DateTime.Now - dtStart).TotalSeconds + " seconds");
			foreach (string sFile in asFiles)
			{
				AddFileToLibrary(sFile, bValidate, bForceHashRecalc);
				nCount++;
				ProgressMonitorArgs e = new ProgressMonitorArgs(asFiles.Length, nCount, sFile);
				userInterface.ShowProgress(System.Threading.Thread.CurrentThread, e);

				if (nCount % 500 == 0)
				{
					TimeSpan tsTaken = DateTime.Now - dtStart;
					System.Diagnostics.Debug.WriteLine("Processed " + nCount + " records in " + (int)(tsTaken.TotalMinutes) + ":" + tsTaken.Seconds.ToString("00"));
				}
			}
		}

		/// <summary>
		/// Refreshes the library for the given path, adding new files, removing missing files, and refreshing ID3 tags.
		/// </summary>
		/// <param name="sFile"></param>
		public static void RefreshLibraryForPath(IProgressMonitor userInterface, string sPath)
		{
			AddPathToLibrary(userInterface, sPath, false);
		}

		/// <summary>
		/// Refreshes the library for the given path, adding new files, removing missing files, and refreshing ID3 tags.
		/// Untested: New higher performance version
		/// </summary>
		/// <param name="sFile"></param>
		public static void RefreshLibraryForPathNew(IProgressMonitor userInterface, string sPath)
		{
			// Get list of all files in path
			string[] asFiles = Directory.GetFiles(sPath, "*.mp3", SearchOption.AllDirectories);

			// Create temp table
			string sSQL = "create temporary table TRACKS_TEMP (FILENAME VARCHAR(1000) PRIMARY KEY NOT NULL)";
			ExecuteNonQuery(sSQL);

			// Load files into temp table
			foreach (string sFile in asFiles)
			{
				sSQL = "insert into TRACKS_TEMP (FILENAME) values (" + FormatSQL(sFile) + ")";
				ExecuteNonQuery(sSQL);
			}

			// Join track database (where path matches given path) to temp table and remove files that aren't there
			sSQL = "delete from TRACKS where FILENAME like " + FormatSQL(sPath + "%") + " and FILENAME not in (select FILENAME from TRACKS_TEMP)";
			ExecuteNonQuery(sSQL);

			// Refresh tags of remaining files in track database (where path matches given path)
			int nCount = 0;
			sSQL = "select FILENAME from TRACKS where FILENAME like " + FormatSQL(sPath + "%");
			using (DbDataReader reader = ExecuteReader(sSQL))
			{
				while (reader.Read())
				{
					string sFile = reader["FILENAME"].ToString();
					TrackInfo t = MediaUtil.GetTrackInfoForFile(sFile);
					if (t.Error.Length == 0)
					{
						UpdateTrackInfo(t);
					}
					nCount++;
					ProgressMonitorArgs e = new ProgressMonitorArgs(asFiles.Length, nCount, sFile);
					userInterface.ShowProgress(System.Threading.Thread.CurrentThread, e);
				}
			}

			// Join temp table to track database and remove from temp table anything that matches track database
			sSQL = "delete from TRACKS_TEMP where FILENAME like " + FormatSQL(sPath + "%") + " and FILENAME in (select FILENAME from TRACKS)";
			ExecuteNonQuery(sSQL);

			// For each remaining record in the temp table, add the track to the database
			sSQL = "select FILENAME from TRACKS_TEMP where FILENAME like " + FormatSQL(sPath + "%");
			using (DbDataReader reader = ExecuteReader(sSQL))
			{
				while (reader.Read())
				{
					string sFile = reader["FILENAME"].ToString();
					AddFileToLibrary(sFile, false, true);
					nCount++;
					ProgressMonitorArgs e = new ProgressMonitorArgs(asFiles.Length, nCount, sFile);
					userInterface.ShowProgress(System.Threading.Thread.CurrentThread, e);
				}
			}

			// Close connection, which will reopen automatically, to drop the temp table (can't call "drop table TRACKS_TEMP or it errors for no apparent reason)
			Database.Close();
		}

		/// <summary>
		/// Reloads the library for the given path, wiping out everything and starting over.
		/// </summary>
		/// <param name="sFile"></param>
		public static void ReloadLibraryForPath(IProgressMonitor userInterface, string sPath)
		{
			using (SQLiteTransaction trans = MediaLibrary.Database.BeginTransaction())
			{
				try
				{
					string sSQL = "delete from TRACKS where FILENAME like " + FormatSQL(sPath + "%");

					ExecuteNonQuery(sSQL);
					AddPathToLibrary(userInterface, sPath, true);
				}
				catch (Exception ex)
				{
					trans.Rollback();
					MessageBox.Show(ex.Message);
					return;
				}

				trans.Commit();
			}
		}

		/// <summary>
		/// Updates the library entry for the given file with the given track information.
		/// </summary>
		/// <param name="t"></param>
		private static void UpdateTrackInfo(TrackInfo t)
		{
			string sSQL = "update TRACKS set ARTIST = " + FormatSQL(t.Artist) + ", TITLE = " + FormatSQL(t.Title) + ", ALBUM = " + FormatSQL(t.Album) +
				", TRACK = " + FormatSQL(t.Track) + ", YEAR = " + FormatSQL(t.Year) + ", GENRE = " + FormatSQL(t.Genre) + ", DURATION = " + FormatSQL(t.Duration) +
				", BITRATE = " + FormatSQL(t.BitRate) + " where FILENAME = " + FormatSQL(t.File);

			try
			{
				ExecuteNonQuery(sSQL);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		/// <summary>
		/// Searches the library for the first valid file found that matches the given hash.
		/// </summary>
		/// <param name="t"></param>
		public static string FindValidFileForHash(string sHash)
		{
			string sSQL = "select FILENAME from TRACKS where HASH = " + FormatSQL(sHash);

			try
			{
				using (DbDataReader reader = ExecuteReader(sSQL))
				{
					while (reader.Read())
					{
						string sPath = reader["FILENAME"].ToString();
						if (File.Exists(sPath))
						{
							return sPath;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}

			return string.Empty;
		}

		/// <summary>
		/// Updates the play information to indicate that the given track has been played.
		/// </summary>
		/// <param name="t"></param>
		public static void CountPlay(TrackInfo t)
		{
			try
			{
				string sSQL = "select HASH from PLAYS where HASH = " + FormatSQL(t.Hash);

				using (DbDataReader reader = ExecuteReader(sSQL))
				{
					if (reader.Read())
					{
						sSQL = "update PLAYS set PLAYCOUNT = PLAYCOUNT + 1, LASTPLAY = " + FormatSQL(DateTime.Now) + " where HASH = " + FormatSQL(t.Hash);
					}
					else
					{
						sSQL = "insert into PLAYS (HASH, PLAYCOUNT, LASTPLAY) values (" + FormatSQL(t.Hash) + ", 1, " + FormatSQL(DateTime.Now) + ")";
					}
				}
				ExecuteNonQuery(sSQL);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		/// <summary>
		/// Gets how many times the given track has been played.  The TrackInfo object must have the Hash defined.
		/// </summary>
		/// <param name="t"></param>
		/// <param name="dtLastPlayed"></param>
		/// <returns></returns>
		public static int GetPlayCount(TrackInfo t, out DateTime dtLastPlayed)
		{
			dtLastPlayed = new DateTime(1900, 1, 1);
			string sSQL = "select PLAYCOUNT, LASTPLAY from PLAYS where HASH = " + FormatSQL(t.Hash);

			using (DbDataReader reader = ExecuteReader(sSQL))
			{
				if (reader.Read())
				{
					int nCount = Convert.ToInt32(reader["PLAYCOUNT"]);
					if (nCount > 0)
					{
						dtLastPlayed = Convert.ToDateTime(reader["LASTPLAY"]);
					}

					return nCount;
				}
			}

			return 0;
		}

		/// <summary>
		/// Adds the given search path to the media library.
		/// </summary>
		/// <param name="sFile"></param>
		public static void AddPath(string sPath)
		{
			string sSQL = "insert into PATHS (PATH) values (" + FormatSQL(sPath) + ")";
			ExecuteNonQuery(sSQL);
		}

		/// <summary>
		/// Removes the given search path from the media library.
		/// </summary>
		/// <param name="sPath"></param>
		public static void RemovePath(string sPath)
		{
			string sSQL = "delete from PATHS where PATH = " + FormatSQL(sPath);
			ExecuteNonQuery(sSQL);
		}

		/// <summary>
		/// Gets the list of search paths from the media library.
		/// </summary>
		/// <param name="sFile"></param>
		public static List<string> GetPaths()
		{
			string sSQL = "select PATH from PATHS";
			List<string> asPaths = new List<string>();
			using (DbDataReader reader = ExecuteReader(sSQL))
			{
				while (reader.Read())
				{
					asPaths.Add(reader["PATH"].ToString());
				}

				return asPaths;
			}
		}

		/// <summary>
		/// Removes the given file from the media library.  Does not affect the file on disk.
		/// </summary>
		/// <param name="sFile"></param>
		public static void DeleteFile(string sFile)
		{
			string sSQL = "delete from TRACKS where FILENAME = " + FormatSQL(sFile);
			ExecuteNonQuery(sSQL);
		}

		/// <summary>
		/// Moves the given file in the media library to a new filename.  Does not affect the file on disk.
		/// </summary>
		/// <param name="sSourceFile"></param>
		/// <param name="sDestFile"></param>
		public static void MoveFile(string sSourceFile, string sDestFile)
		{
			string sSQL = "update TRACKS set FILENAME = " + FormatSQL(sDestFile) + " where FILENAME = " + FormatSQL(sSourceFile);
			ExecuteNonQuery(sSQL);
		}

		/// <summary>
		/// Deletes everything from the media library meeting the given criteria.
		/// </summary>
		/// <param name="sFile"></param>
		public static void DeleteLibrary(string sWhere)
		{
			if (string.IsNullOrEmpty(sWhere))
			{
				sWhere = " where 1 = 0";
			}
			string sSQL = "delete from TRACKS " + sWhere;
			ExecuteNonQuery(sSQL);
		}

		/// <summary>
		/// Clears the entire media library.
		/// </summary>
		public static void DeleteLibrary()
		{
			string sSQL = "delete from TRACKS";
			ExecuteNonQuery(sSQL);
		}

		/// <summary>
		/// Clears the entire play count list.
		/// </summary>
		public static void DeletePlayCounts()
		{
			string sSQL = "delete from PLAYS";
			ExecuteNonQuery(sSQL);
		}

		/// <summary>
		/// Optimizes the storage file of the media library.
		/// </summary>
		/// <param name="sFile"></param>
		public static void OptimizeLibrary()
		{
			string sSQL = "vacuum";
			ExecuteNonQuery(sSQL);
		}

		public static string FormatSQL(object o)
		{
			return FormatSQL(o, false);
		}

		public static string FormatSQL(object o, bool bLike)
		{
			if (o == null)
			{
				return "NULL";
			}
			else if (bLike)
			{
				//return "'%" + ((string)o).Replace("'", "''").Replace("\\", "\\\\") + "%'";
				return "'%" + ((string)o).Replace("'", "''") + "%'";
			}
			else if (o is string)
			{
				//return "'" + ((string)o).Replace("'", "''").Replace("\\", "\\\\") + "'";
				return "'" + ((string)o).Replace("'", "''") + "'";
			}
			else if (o is DateTime)
			{
				return "'" + ((DateTime)o).ToString("yyyy-MM-dd HH:mm:ss") + "'";
			}
			else if (o is bool)
			{
				return (bool)o ? "1" : "0";
			}
			else
			{
				return o.ToString();
			}
		}

		public static int ExecuteNonQuery(string sSQL)
		{
			SQLiteCommand cmd = new SQLiteCommand(sSQL, MediaLibrary.Database);

			try
			{
				return cmd.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				return -1;
			}
		}

		public static DbDataReader ExecuteReader(string sSQL)
		{
			SQLiteCommand cmd = new SQLiteCommand(sSQL, MediaLibrary.Database);
			SQLiteDataReader reader = cmd.ExecuteReader();
			return reader;
		}

		public static DataTable ExecuteDataTable(string sSQL)
		{
			DataSet ds = new DataSet();
			SQLiteDataAdapter adapter = new SQLiteDataAdapter(sSQL, MediaLibrary.Database);
			adapter.Fill(ds, "RESULTS");
			return ds.Tables["RESULTS"];
		}

	}

	public enum SearchFields
	{
		None = 0,
		Title = 1,
		Artist = 2,
		Album = 4,
		AlbumArtist = 8,
		Year = 16,
		Genre = 32,
		Filename = 64
	}

}
