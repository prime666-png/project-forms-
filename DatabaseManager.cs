using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace NotesApp
{
    public class DatabaseManager
    {
        private readonly string _dbPath;
        private readonly string _connectionString;

        public DatabaseManager()
        {
            _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notes.db");
            _connectionString = $"Data Source={_dbPath};Version=3;";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();

                string createTableSql = @"
                    CREATE TABLE IF NOT EXISTS Notes (
                        Id      INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title   TEXT    NOT NULL,
                        Content TEXT    NOT NULL
                    );";

                using (var command = new SQLiteCommand(createTableSql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetAllNotes()
        {
            var dt = new DataTable();

            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string selectSql = "SELECT Id, Title, Content FROM Notes ORDER BY Id DESC;";
                using (var adapter = new SQLiteDataAdapter(selectSql, connection))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public DataTable SearchNotesByTitle(string searchText)
        {
            var dt = new DataTable();

            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string searchSql = @"
                    SELECT Id, Title, Content 
                    FROM Notes 
                    WHERE Title LIKE @search 
                    ORDER BY Id DESC;";

                using (var command = new SQLiteCommand(searchSql, connection))
                {
                    command.Parameters.AddWithValue("@search", $"%{searchText}%");
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public void AddNote(string title, string content)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string insertSql = "INSERT INTO Notes (Title, Content) VALUES (@title, @content);";
                using (var command = new SQLiteCommand(insertSql, connection))
                {
                    command.Parameters.AddWithValue("@title", title);
                    command.Parameters.AddWithValue("@content", content);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateNote(int id, string title, string content)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string updateSql = "UPDATE Notes SET Title = @title, Content = @content WHERE Id = @id;";
                using (var command = new SQLiteCommand(updateSql, connection))
                {
                    command.Parameters.AddWithValue("@title", title);
                    command.Parameters.AddWithValue("@content", content);
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteNote(int id)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string deleteSql = "DELETE FROM Notes WHERE Id = @id;";
                using (var command = new SQLiteCommand(deleteSql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}