using BusinessLayer;
using MediaRatingsPlatform.DataAccessLayer.Repositories;
using MediaRatingsPlatform.Models.Media;
using MediaRatingsPlatform.Models.Media.Enums;
using MediaRatingsPlatform.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MediaRatingsPlatform.BusinessLayer.Controllers
{
    public class MediaController
    {
        private static MediaRepository mediaRepository = new MediaRepository();

        public static void AddMedia(HttpListenerContext context)
        {
            try
            {
                string body = new StreamReader(context.Request.InputStream, Encoding.UTF8).ReadToEnd();

                JsonDocument doc = JsonDocument.Parse(body);
                JsonElement root = doc.RootElement;

                string type = root.GetProperty("media_type").GetString()
                              ?? throw new Exception("media_type fehlt");

                // GenreStrings auslesen
                List<string> genreStrings = new List<string>();
                if (root.TryGetProperty("genre_types", out var genreElement))
                {
                    foreach (var g in genreElement.EnumerateArray())
                        genreStrings.Add(g.GetString()!);
                }

                // Ungültige Genres prüfen
                List<string> invalidGenres = new List<string>();
                if (type.Equals("Game", StringComparison.OrdinalIgnoreCase))
                {
                    foreach (var g in genreStrings)
                        if (!Enum.TryParse<EGameGenre>(g, true, out _))
                            invalidGenres.Add(g);
                }
                else if (type.Equals("Movie", StringComparison.OrdinalIgnoreCase) ||
                         type.Equals("Series", StringComparison.OrdinalIgnoreCase))
                {
                    foreach (var g in genreStrings)
                        if (!Enum.TryParse<EMovieSeries>(g, true, out _))
                            invalidGenres.Add(g);
                }

                if (invalidGenres.Any())
                {
                    // Fehlermeldung an Postman senden und Methode verlassen
                    ControllerHelper.SendOutputText(context,
                        "Ungültige Genres: " + string.Join(", ", invalidGenres),
                        400);
                    return;
                }

                // Jetzt normales Deserialisieren in Game/MovieSeries, Enums sind gültig
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters =
                    {
                        new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
                        new MediaConverter()
                    }
                };

                // Media-Objekt aus JSON
                MediaEntity media = JsonSerializer.Deserialize<MediaEntity>(body, options)
                    ?? throw new Exception("Ungültige oder leere JSON-Daten.");

                // Token/User prüfen
                if (!getUsernameFromToken(context).Equals(media.userName))
                    throw new Exception("Falscher Username in JSON");

                // Media speichern
                mediaRepository.AddMedia(media);

                ControllerHelper.SendOutputText(context, "Media erfolgreich hinzugefügt", 201);
            }
            catch (Exception ex)
            {
                ControllerHelper.SendOutputText(context,
                    $"Fehler beim Hinzufügen des Media: {ex.Message}", 500);
            }
        }



        public static void GetAllMedia(HttpListenerContext context)
        {
            try
            {
                // Alle Media-Objekte aus der DB holen
                List<MediaEntity> mediaList = mediaRepository.GetAllMedia();

                // Wir erstellen eine Liste von Objekten, die polymorph korrekt serialisiert werden
                List<MediaEntity> outputList = new List<MediaEntity>();

                foreach(MediaEntity media in mediaList)
                {
                    if (media is Game game)
                    {
                        /*
                        outputList.Add(new Game
                        {
                            Id = media.Id,
                            userName = media.userName,
                            titel = media.titel,
                            description = media.description,
                            mediaType = media.mediaType,
                            releaseYear = media.releaseYear,
                            ageRestriction = media.ageRestriction,
                            genreTypes = game.genreTypes // List<EGameGenre>
                        });
                        */
                        outputList.Add(game);
                    }
                    else if (media is MovieSeries movie)
                    {
                        /*
                        outputList.Add(new MovieSeries
                        {
                            Id = media.Id,
                            userName = media.userName,
                            titel = media.titel,
                            description = media.description,
                            mediaType = media.mediaType,
                            releaseYear = media.releaseYear,
                            ageRestriction = media.ageRestriction,
                            genreTypes = movie.genreTypes // List<EMovieSeries>
                        });
                        */
                        outputList.Add(movie);
                    }
                    /*
                    else
                    {
                        outputList.Add(media); 
                    }
                    */
                }

                // JSON ausgeben
                var options = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
                    Converters = { new JsonStringEnumConverter(), new MediaConverter() },
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping //damit ä ö ü angezeigt werden
                };

                string json = System.Text.Json.JsonSerializer.Serialize(outputList, options);

                // Antwort senden
                ControllerHelper.SendOutputText(context, json, 200);
            }
            catch (Exception ex)
            {
                // Fehlerbehandlung
                ControllerHelper.SendOutputText(context, $"Fehler beim Laden der Medien: {ex.Message}", 500);
            }
        }


        public static string getUsernameFromToken(HttpListenerContext context)
        {
            // Token aus Header lesen
            string? token = context.Request.Headers["Token"];

            if (string.IsNullOrEmpty(token))
                throw new Exception("Fehlender Token im Header.");

            // Benutzer zum Token abrufen
            UserEntity user = TokenService.GetUserFromToken(token)
                ?? throw new Exception("Ungültiges Token.");

            return user.username;
        }

    }
}
