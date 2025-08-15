using Microsoft.Data.Sqlite;
using System.IO;

namespace lect_cbz
{
    public static class Database
    {
        private static string dbPath = "data.db";

        public static void Initialize()
        {
            if (!File.Exists(dbPath))
            {
                using var connection = new SqliteConnection($"Data Source={dbPath}");
                connection.Open();

                var command = connection.CreateCommand();

                command.CommandText = @"
                    CREATE TABLE users (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        username TEXT NOT NULL UNIQUE,
                        password TEXT NOT NULL
                    );

                    CREATE TABLE favoris (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        user_id INTEGER NOT NULL,
                        chemin TEXT NOT NULL,
                        FOREIGN KEY(user_id) REFERENCES users(id)
                    );

                    CREATE TABLE historique (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        user_id INTEGER NOT NULL,
                        chemin TEXT NOT NULL,
                        date_consultation DATETIME DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY(user_id) REFERENCES users(id)
                    );
                ";

                command.ExecuteNonQuery();
                connection.Close();
            }
        }
    }
}
