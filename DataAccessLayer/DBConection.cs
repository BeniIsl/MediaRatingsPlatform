using Npgsql;
using System;

namespace DataAccessLayer
{
    public class DBConection
    {
        private readonly string _connString = "Host=localhost;Port=5432;Username=postgres;Password=user;Database=postgres";
        public DBConection()
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            using var transaction = conn.BeginTransaction();

            try
            {
                // Tabelle users
                const string createUsersTable = @"
                CREATE TABLE IF NOT EXISTS users (
                    id SERIAL PRIMARY KEY,
                    username VARCHAR(50) NOT NULL UNIQUE,
                    password VARCHAR(100) NOT NULL
                );";

                using (var cmd = new NpgsqlCommand(createUsersTable, conn, transaction))
                    cmd.ExecuteNonQuery();

                // Tabelle media
                const string createMediaTable = @"
                CREATE TABLE IF NOT EXISTS media (
                    id SERIAL PRIMARY KEY,
                    user_name VARCHAR(200) REFERENCES users(username) ON DELETE SET NULL,
                    titel VARCHAR(200) NOT NULL,
                    description TEXT,
                    media_type VARCHAR(20) NOT NULL,
                    release_year INTEGER,
                    age_restriction INTEGER
                );";

                using (var cmd = new NpgsqlCommand(createMediaTable, conn, transaction))
                    cmd.ExecuteNonQuery();

                // Tabelle media_genres
                const string createMediaGenresTable = @"
                CREATE TABLE IF NOT EXISTS media_genres (
                    id SERIAL PRIMARY KEY,
                    media_id INTEGER REFERENCES media(id) ON DELETE CASCADE,
                    genre VARCHAR(50) NOT NULL,
                    genre_type VARCHAR(20) NOT NULL
                );";

                using (var cmd = new NpgsqlCommand(createMediaGenresTable, conn, transaction))
                    cmd.ExecuteNonQuery();

                transaction.Commit();

                // Optional: Nur für Debugging
                // Console.WriteLine("Tabellen 'users', 'media' und 'media_genres' erfolgreich erstellt (falls nicht vorhanden).");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine("Fehler beim Erstellen der Tabellen: " + ex.Message);
                throw;
            }
        }
    }
}
