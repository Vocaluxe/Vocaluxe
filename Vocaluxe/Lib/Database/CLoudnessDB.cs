#region license
// This file is part of Vocaluxe.
// 
// Vocaluxe is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// Vocaluxe is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with Vocaluxe. If not, see <http://www.gnu.org/licenses/>.
#endregion

using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using Vocaluxe.Base;
using VocaluxeLib.Log;

namespace Vocaluxe.Lib.Database
{
    public struct SLoudnessEntry
    {
        public long FileSize;
        public long LastWrite;
        public float Loudness;
        // True peak if the song is boosted, otherwise the sample peak
        public float Peak;
        public bool Failed;
    }

    public class CLoudnessDB : CDatabaseBase
    {
        private const int _SqliteError = 1;
        private const int _SqliteCorrupt = 11;
        private const int _SqliteNotADatabase = 26;

        private SqliteTransaction _Transaction;

        public CLoudnessDB(string filePath) : base(filePath) { }

        public override bool Init()
        {
            lock (_Mutex)
            {
                if (!base.Init())
                {
                    return false;
                }

                if (_Version == CSettings.DatabaseLoudnessVersion)
                {
                    return true;
                }

                try
                {
                    _Create();
                    return true;
                }
                catch (SqliteException e) when (_IsDamaged(e))
                {
                    CLog.Warning(e, "Loudness DB is damaged and will be recreated");
                    return _Reset();
                }
                catch (Exception e)
                {
                    CLog.Error(e, "Error creating Loudness DB");
                    return false;
                }
            }
        }

        public override void Close()
        {
            lock (_Mutex)
            {
                try
                {
                    _Commit();
                }
                finally
                {
                    base.Close();
                }
            }
        }

        public Dictionary<string, SLoudnessEntry> LoadAll()
        {
            var entries = new Dictionary<string, SLoudnessEntry>(StringComparer.Ordinal);
            lock (_Mutex)
            {
                if (_Connection == null)
                {
                    return entries;
                }

                try
                {
                    using (var command = new SqliteCommand("SELECT Path, FileSize, LastWrite, Loudness, Peak, Failed FROM Loudness", _Connection, _Transaction))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            entries[reader.GetString(0)] = new SLoudnessEntry
                            {
                                FileSize = reader.GetInt64(1),
                                LastWrite = reader.GetInt64(2),
                                Loudness = reader.GetFloat(3),
                                Peak = reader.GetFloat(4),
                                Failed = reader.GetBoolean(5)
                            };
                        }
                    }
                }
                catch (SqliteException e) when (_IsDamaged(e))
                {
                    CLog.Warning(e, "Loudness DB is damaged and will be recreated");
                    entries.Clear();
                    _Reset();
                }
            }

            return entries;
        }

        public void Store(string path, SLoudnessEntry entry)
        {
            lock (_Mutex)
            {
                if (_Connection == null)
                {
                    return;
                }

                if (_Transaction == null)
                {
                    _Transaction = _Connection.BeginTransaction();
                }

                using (var command = new SqliteCommand())
                {
                    command.Connection = _Connection;
                    command.Transaction = _Transaction;
                    command.CommandText = "INSERT OR REPLACE INTO Loudness (Path, FileSize, LastWrite, Loudness, Peak, Failed) VALUES (@path, @size, @lastWrite, @loudness, @peak, @failed)";
                    command.Parameters.AddWithValue("@path", path);
                    command.Parameters.AddWithValue("@size", entry.FileSize);
                    command.Parameters.AddWithValue("@lastWrite", entry.LastWrite);
                    command.Parameters.AddWithValue("@loudness", entry.Loudness);
                    command.Parameters.AddWithValue("@peak", entry.Peak);
                    command.Parameters.AddWithValue("@failed", entry.Failed);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(string path)
        {
            lock (_Mutex)
            {
                if (_Connection == null)
                {
                    return;
                }

                if (_Transaction == null)
                {
                    _Transaction = _Connection.BeginTransaction();
                }

                using (var command = new SqliteCommand())
                {
                    command.Connection = _Connection;
                    command.Transaction = _Transaction;
                    command.CommandText = "DELETE FROM Loudness WHERE Path = @path";
                    command.Parameters.AddWithValue("@path", path);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Commit()
        {
            lock (_Mutex)
            {
                _Commit();
            }
        }

        private void _Commit()
        {
            if (_Transaction == null)
            {
                return;
            }

            // Don't keep the transaction if the commit fails, it can't be used anymore
            using (var transaction = _Transaction)
            {
                _Transaction = null;
                transaction.Commit();
            }
        }

        private static bool _IsDamaged(SqliteException e)
        {
            return e.SqliteErrorCode == _SqliteError || e.SqliteErrorCode == _SqliteCorrupt || e.SqliteErrorCode == _SqliteNotADatabase;
        }

        private void _Create()
        {
            using (var transaction = _Connection.BeginTransaction())
            using (var command = new SqliteCommand())
            {
                command.Connection = _Connection;
                command.Transaction = transaction;
                command.CommandText = "DROP TABLE IF EXISTS Loudness; DROP TABLE IF EXISTS Version;";
                command.ExecuteNonQuery();

                command.CommandText = "CREATE TABLE Loudness (Path TEXT NOT NULL PRIMARY KEY, FileSize INTEGER NOT NULL, " +
                                      "LastWrite INTEGER NOT NULL, Loudness REAL NOT NULL, Peak REAL NOT NULL, Failed INTEGER NOT NULL);";
                command.ExecuteNonQuery();

                command.CommandText = "CREATE TABLE Version (Value INTEGER NOT NULL);";
                command.ExecuteNonQuery();

                command.CommandText = "INSERT INTO Version (Value) VALUES(@Value)";
                command.Parameters.AddWithValue("@Value", CSettings.DatabaseLoudnessVersion);
                command.ExecuteNonQuery();

                transaction.Commit();
            }
        }

        private bool _Reset()
        {
            try
            {
                SqliteConnection.ClearPool(_Connection);
                base.Close();
                File.Delete(_FilePath);
                File.Delete(_FilePath + "-journal");
                if (!base.Init())
                {
                    return false;
                }

                _Create();
                return true;
            }
            catch (Exception e)
            {
                CLog.Error(e, "Error recreating Loudness DB");
                base.Close();
                return false;
            }
        }
    }
}
