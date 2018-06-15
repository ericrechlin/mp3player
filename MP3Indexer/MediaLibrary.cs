// Copyright 2013-2016 Eric Rechlin
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SQLite;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace MP3Player
{
	public class MediaLibrary
	{
		private static SQLiteConnection m_connection = null;
		private static List<string> m_asErrors = new List<string>();

		/// <summary />
		/// Defines a collation that ignores both case and accents.  Only works for "=" (SQLLite does not use collations for "LIKE").
		/// To use, add " collate UTF8CIAI" to the query.
		/// To initialize, use SQLiteFunction.RegisterFunction() before all connections are open.
		/// </summary />
		[SQLiteFunction(FuncType = FunctionType.Collation, Name = "UTF8CIAI")]
		public class SQLiteCaseInsensitiveAccentInsensitiveCollation : SQLiteFunction
		{
			public override int Compare(string s1, string s2)
			{
				return string.Compare(s1, s2, CultureInfo.CurrentCulture, CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreCase);
			}
		}

		/// <summary />
		/// Defines a scalar function that removes all accents.
		/// To use, add "noaccent(...)" to the query.
		/// To initialize, use SQLiteFunction.RegisterFunction() before all connections are open.
		/// </summary />
		[SQLiteFunction(FuncType = FunctionType.Scalar, Name = "NOACCENT")]
		public class SQLiteNoAccentFunction : SQLiteFunction
		{
			public override object Invoke(object[] args)
			{
				return MediaLibrary.ToASCII((string)args[0]);
			}
		}

		internal static string ToASCII(string s)
		{
			char[] charsOriginal = s.ToCharArray();
			char[] charsEncoded = Encoding.UTF8.GetChars(Encoding.GetEncoding("ISO-8859-8").GetBytes(s));
			for (int i = 0; i < charsEncoded.Length; i++)
			{
				int nCode = (int)charsEncoded[i];
				if (nCode == 63 || nCode == 65533)
				{
					charsEncoded[i] = charsOriginal[i];
				}
			}
			return new string(charsEncoded);
		}

		public static SQLiteConnection Database
		{
			get
			{
				if (m_connection == null)
				{
					SQLiteFunction.RegisterFunction(typeof(SQLiteCaseInsensitiveAccentInsensitiveCollation));
					SQLiteFunction.RegisterFunction(typeof(SQLiteNoAccentFunction));
					m_connection = new SQLiteConnection("Data Source=music.db");
				}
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

						sSQL = "update TRACKS set ARTIST = " + FormatSQL(t.Artist) + ", ARTIST_AI = " + FormatSQL(ToASCII(t.Artist)) + ", TITLE = " + FormatSQL(t.Title) +
							", TITLE_AI = " + FormatSQL(ToASCII(t.Title)) + ", ALBUM = " + FormatSQL(t.Album) + ", ALBUM_AI = " + FormatSQL(ToASCII(t.Album)) + ", TRACK = " +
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
					"ARTIST, ARTIST_AI, TITLE, TITLE_AI, ALBUM, ALBUM_AI, TRACK, YEAR, GENRE, DURATION, BITRATE, FILENAME, HASH) values (" +
					FormatSQL(t.Artist) + ", " + FormatSQL(ToASCII(t.Artist)) + ", " + FormatSQL(t.Title) + ", " + FormatSQL(ToASCII(t.Title)) + ", " + 
					FormatSQL(t.Album) + ", " + FormatSQL(ToASCII(t.Album)) + ", " + FormatSQL(t.Track) + ", " + FormatSQL(t.Year) + ", " +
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
			// Default to searching all fields if none are specified
			if (fields == SearchFields.None)
			{
				fields = SearchFields.Album | SearchFields.Artist | SearchFields.Filename | SearchFields.Genre | SearchFields.Title | SearchFields.Year;
			}

			string sWhereClause = string.Empty;
			List<SearchTerm> aTerms = new List<SearchTerm>();
			string sTerm = string.Empty;
			bool bInTerm = false;

			// If they don't specify a field prefix before each term, default to the general option
			SearchFields fieldLast = fields;

			char[] acLetters = sSearchText.ToCharArray();
			foreach (char cLetter in acLetters)
			{
				if (cLetter == '"')
				{
					// Found a quote, so add what we have so far if we have something
					if (sTerm.Length > 0)
					{
						aTerms.Add(new SearchTerm(sTerm, fieldLast));
						fieldLast = fields;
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
							// A term has ended.  Add it and keep going and reset the defaults.
							aTerms.Add(new SearchTerm(sTerm, fieldLast));
							sTerm = string.Empty;
							fieldLast = fields;
						}
					}
				}
				else if (cLetter == ':')
				{
					// Found a colon, so see if we just had a keyword
					SearchFields fieldKeyword = MediaLibrary.StringToSearchFields(sTerm);
					if (fieldKeyword != SearchFields.None)
					{
						// Colon was prefixed by a valid keyword, so identify it as that instead of what they checked
						fieldLast = fieldKeyword;
						sTerm = string.Empty;
					}
					else
					{
						// Still inside a term (just an ordinary colon), so add the character.
						sTerm += cLetter;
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
				aTerms.Add(new SearchTerm(sTerm, fieldLast));
			}

			StringBuilder sbWhereClause = new StringBuilder();
			foreach (SearchTerm item in aTerms)
			{
				// Each term is required to be somewhere
				if (sbWhereClause.Length > 0)
				{
					sbWhereClause.Append(") and (");
				}

				// But the term only has to match at least one of the fields requested to search
				StringBuilder sbInnerClause = new StringBuilder();
				if ((item.Fields & SearchFields.Title) != SearchFields.None)
				{
					sbInnerClause.Append("T.TITLE_AI like " + MediaLibrary.FormatSQL(ToASCII(item.Term), true));
				}

				if ((item.Fields & SearchFields.Artist) != SearchFields.None)
				{
					if (sbInnerClause.Length > 0)
					{
						sbInnerClause.Append(" or ");
					}

					sbInnerClause.Append("T.ARTIST_AI like " + MediaLibrary.FormatSQL(ToASCII(item.Term), true));
				}

				if ((item.Fields & SearchFields.Album) != SearchFields.None)
				{
					if (sbInnerClause.Length > 0)
					{
						sbInnerClause.Append(" or ");
					}

					sbInnerClause.Append("T.ALBUM_AI like " + MediaLibrary.FormatSQL(ToASCII(item.Term), true));
				}

				if ((item.Fields & SearchFields.Year) != SearchFields.None)
				{
					if (sbInnerClause.Length > 0)
					{
						sbInnerClause.Append(" or ");
					}

					sbInnerClause.Append("T.YEAR like " + MediaLibrary.FormatSQL(item.Term, true));

					string[] asYears = item.Term.Split('-');
					if (asYears.Length == 2)
					{
						if (sbInnerClause.Length > 0)
						{
							sbInnerClause.Append(" or ");
						}

						int nFrom;
						if (!Int32.TryParse(asYears[0], out nFrom))
						{
							nFrom = 0;
						}
						int nTo;
						if (!Int32.TryParse(asYears[1], out nTo))
						{
							nTo = 9999;
						}

						sbInnerClause.Append("T.YEAR between " + nFrom + " and " + nTo);
					}
				}

				if ((item.Fields & SearchFields.Genre) != SearchFields.None)
				{
					if (sbInnerClause.Length > 0)
					{
						sbInnerClause.Append(" or ");
					}

					sbInnerClause.Append("T.GENRE like " + MediaLibrary.FormatSQL(item.Term, true));
				}

				if ((item.Fields & SearchFields.Filename) != SearchFields.None)
				{
					if (sbInnerClause.Length > 0)
					{
						sbInnerClause.Append(" or ");
					}

					sbInnerClause.Append("T.FILENAME like " + MediaLibrary.FormatSQL(item.Term, true));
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
		/// Class to hold a search term (field and value combination).
		/// Used internally by BuildQueryString.
		/// </summary>
		private class SearchTerm
		{
			public string Term;
			public SearchFields Fields;

			public SearchTerm(string sTerm, SearchFields fields)
			{
				this.Term = sTerm;
				this.Fields = fields;
			}
		}

		/// <summary>
		/// Converts a string (used as a tag by the user to identify search fields) to the corresponding SearchFields object.
		/// Used internally by BuildQueryString.
		/// </summary>
		/// <param name="sSearchField"></param>
		/// <returns></returns>
		private static SearchFields StringToSearchFields(string sSearchField)
		{
			switch (sSearchField)
			{
				case "artist":
					return SearchFields.Artist;
				case "album":
					return SearchFields.Album;
				case "filename":
					return SearchFields.Filename;
				case "genre":
					return SearchFields.Genre;
				case "title":
					return SearchFields.Title;
				case "year":
					return SearchFields.Year;
			}

			return SearchFields.None;
		}

		/// <summary>
		/// Checks all files in the library matching a given path, removing any that are missing, and optionally refreshing the tags.  Not used at present.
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
		/// Verifies all files in the library that aren't in a search path.  These are additional files added manually.
		/// If they don't exist, remove them.  If they do exist, optionally refresh their tags.
		/// </summary>
		/// <param name="sFile"></param>
		public static void RefreshTracksNotInPaths(IProgressMonitor userInterface, bool bRefreshTags, bool bForceHashRecalc)
		{
			string sSQL = "select T.FILENAME from TRACKS T left outer join PATHS P on T.FILENAME like P.PATH || '%' where P.PATH is null";

			try
			{
				using (DbDataReader reader = ExecuteReader(sSQL))
				{
					while (reader.Read())
					{
						string sFile = reader["FILENAME"].ToString();

						// We have data, so make sure the progress isn't finished yet (set it to a marquee with -1 since we don't really know how many we have)
						ProgressMonitorArgs e = new ProgressMonitorArgs(1, -1, sFile);
						userInterface.ShowProgress(System.Threading.Thread.CurrentThread, e);

						if (!File.Exists(sFile))
						{
							sSQL = "delete from TRACKS where FILENAME = " + FormatSQL(sFile);
							ExecuteNonQuery(sSQL);
						}
						else if (bRefreshTags)
						{
							TrackInfo t = MediaUtil.GetTrackInfoForFile(sFile, false, bForceHashRecalc);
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
		/// Adds the given path to the library, searching all subfolders for files.
		/// </summary>
		/// <param name="sPath"></param>
		/// <param name="bForceHashRecalc"></param>
		public static void AddPathToLibrary(IProgressMonitor userInterface, string sPath, bool bForceHashRecalc)
		{
			int nCount = 0;
			bool bValidate = false;
			ProgressMonitorArgs e = new ProgressMonitorArgs(1, nCount, "Examining files...");
			userInterface.ShowProgress(System.Threading.Thread.CurrentThread, e);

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
				e = new ProgressMonitorArgs(asFiles.Length, nCount, sFile);
				userInterface.ShowProgress(System.Threading.Thread.CurrentThread, e);

				if (nCount % 500 == 0)
				{
					TimeSpan tsTaken = DateTime.Now - dtStart;
					System.Diagnostics.Debug.WriteLine("Processed " + nCount + " records in " + (int)(tsTaken.TotalMinutes) + ":" + tsTaken.Seconds.ToString("00"));
				}
			}
		}

		/// <summary>
		/// Refreshes the library for the given path, adding new files, removing missing files, and optionally refreshing ID3 tags.
		/// </summary>
		/// <param name="sFile"></param>
		public static void RefreshLibraryForPath(IProgressMonitor userInterface, string sPath, bool bRefreshTags)
		{
			int nCount = 0;
			ProgressMonitorArgs e = new ProgressMonitorArgs(1, nCount, "Examining files...");
			userInterface.ShowProgress(System.Threading.Thread.CurrentThread, e);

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

			if (bRefreshTags)
			{
				// Refresh tags of remaining files in track database (where path matches given path)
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
						e = new ProgressMonitorArgs(asFiles.Length, nCount, sFile);
						userInterface.ShowProgress(System.Threading.Thread.CurrentThread, e);
					}
				}
			}
			else
			{
				// Don't refresh the tags, so just update the progress for the files we are skipping
				sSQL = "select count(1) as RECORDS from TRACKS where FILENAME like " + FormatSQL(sPath + "%");
				using (DbDataReader reader = ExecuteReader(sSQL))
				{
					if (reader.Read())
					{
						int nRecords = Convert.ToInt32(reader["RECORDS"]);
						nCount += nRecords;
						e = new ProgressMonitorArgs(asFiles.Length, nCount, "Skipping existing files...");
						userInterface.ShowProgress(System.Threading.Thread.CurrentThread, e);
					}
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
					e = new ProgressMonitorArgs(asFiles.Length, nCount, sFile);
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
			string sSQL = "update TRACKS set ARTIST = " + FormatSQL(t.Artist) + ", ARTIST_AI = " + FormatSQL(ToASCII(t.Artist)) + ", TITLE = " + FormatSQL(t.Title) +
				", TITLE_AI = " + FormatSQL(ToASCII(t.Title)) + ", ALBUM = " + FormatSQL(t.Album) + ", ALBUM_AI = " + FormatSQL(ToASCII(t.Album)) +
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
