using DataAccessLayer;
using MediaRatingsPlatform.Models.Media;
using MediaRatingsPlatform.Models.Media.Enums;
using Npgsql;

namespace MediaRatingsPlatform.DataAccessLayer.Repositories
{
    public class MediaRepository
    {
        private string _connString = "Host=localhost;Port=5432;Username=postgres;Password=user;Database=postgres";

        public MediaRepository()
        {
            new DBConection(); // sorgt dafür, dass die Tabellen existieren
        }

        // Fügt ein Media-Objekt ein
        public void AddMedia(MediaEntity media)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            string insertMediaQuery = @"
            INSERT INTO media (user_name, titel, description, media_type, release_year, age_restriction)
            VALUES (@user_name, @titel, @description, @media_type, @release_year, @age_restriction)
            RETURNING id;";

            using var cmd = new NpgsqlCommand(insertMediaQuery, conn);
            cmd.Parameters.AddWithValue("user_name", media.userName);
            cmd.Parameters.AddWithValue("titel", media.titel);
            cmd.Parameters.AddWithValue("description", media.description ?? "");
            cmd.Parameters.AddWithValue("media_type", media.mediaType.ToString());
            cmd.Parameters.AddWithValue("release_year", media.releaseYear);
            cmd.Parameters.AddWithValue("age_restriction", media.ageRestriction);

            int mediaId = (int)cmd.ExecuteScalar();

            // Genre-Typen speichern
            switch (media)
            {
                case Game game:
                    foreach (var genre in game.genreTypes)
                        InsertGenre(conn, mediaId, genre.ToString(), "Game");
                    break;

                case MovieSeries movie:
                    string genreType = media.mediaType == EMediaTypes.Series ? "Series" : "Movie";
                    foreach (var genre in movie.genreTypes)
                        InsertGenre(conn, mediaId, genre.ToString(), genreType);
                    break;
            }
        }



        public List<MediaEntity> GetAllMedia()
        {
            var mediaList = new List<MediaEntity>();

            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            const string query = @"
            SELECT id, user_name, titel, description, media_type, release_year, age_restriction 
            FROM media;";

            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            // 1️⃣ Alle Medieneinträge zuerst in Speicher laden
            var baseMediaList = new List<(int Id, string UserName, string Titel, string Description, string MediaType, int ReleaseYear, int AgeRestriction)>();

            while (reader.Read())
            {
                baseMediaList.Add((
                    Id: reader.GetInt32(0),
                    UserName: reader.GetString(1),
                    Titel: reader.GetString(2),
                    Description: reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    MediaType: reader.GetString(4),
                    ReleaseYear: reader.GetInt32(5),
                    AgeRestriction: reader.GetInt32(6)
                ));
            }

            reader.Close();

            // 2️⃣ Für jeden Eintrag: Typ bestimmen, Genres abrufen, konkretes Objekt erstellen
            foreach (var row in baseMediaList)
            {
                if (!Enum.TryParse<EMediaTypes>(row.MediaType, true, out var type))
                {
                    Console.WriteLine($"[WARN] Ungültiger Medientyp '{row.MediaType}' bei ID {row.Id} – übersprungen.");
                    continue;
                }

                var genreStrings = GetGenres(conn, row.Id, type.ToString());
                if (genreStrings == null)
                    genreStrings = new List<string>();

                MediaEntity media = CreateMediaFromType(type, genreStrings);

                if (media == null)
                    continue;

                // 3️⃣ Gemeinsame Eigenschaften setzen
                media.Id = row.Id;
                media.userName = row.UserName;
                media.titel = row.Titel;
                media.description = row.Description;
                media.mediaType = type;
                media.releaseYear = row.ReleaseYear;
                media.ageRestriction = row.AgeRestriction;

                mediaList.Add(media);
            }

            return mediaList;
        }



        private List<string> GetGenres(NpgsqlConnection conn, int mediaId, string genreType)
        {
            var genres = new List<string>();
            const string query = "SELECT genre FROM media_genres WHERE media_id = @media_id AND genre_type = @genre_type;";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("media_id", mediaId);
            cmd.Parameters.AddWithValue("genre_type", genreType);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (!reader.IsDBNull(0))
                    genres.Add(reader.GetString(0));
            }

            reader.Close();
            return genres;
        }

        // Hilfsmethode, um Genres einzufügen
        private void InsertGenre(NpgsqlConnection conn, int mediaId, string genre, string genreType)
        {
            string query = @"
                INSERT INTO media_genres (media_id, genre, genre_type)
                VALUES (@media_id, @genre, @genre_type);";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("media_id", mediaId);
            cmd.Parameters.AddWithValue("genre", genre);
            cmd.Parameters.AddWithValue("genre_type", genreType);
            cmd.ExecuteNonQuery();
        }

        private static MediaEntity CreateMediaFromType(EMediaTypes type, List<string> genreStrings)
        {
            return type switch
            {
                EMediaTypes.Game => new Game
                {
                    genreTypes = EnumHelper.StringsToEnumArray<EGameGenre>(genreStrings).ToList(),
                },
                EMediaTypes.Movie or EMediaTypes.Series => new MovieSeries
                {
                    genreTypes = EnumHelper.StringsToEnumArray<EMovieSeries>(genreStrings).ToList()
                },
                _ => null
            };
        }

    }
}
