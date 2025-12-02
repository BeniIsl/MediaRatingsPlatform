using MediaRatingsPlatform.Models.Media.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MediaRatingsPlatform.Models.Media
{
    public class MediaConverter : JsonConverter<MediaEntity>
    {
        public override MediaEntity? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            JsonDocument document = JsonDocument.ParseValue(ref reader);
            JsonElement root = document.RootElement;

            string type = root.GetProperty("media_type").GetString();

            if (type.Equals("Game", StringComparison.OrdinalIgnoreCase))
                return JsonSerializer.Deserialize<Game>(root.GetRawText(), options);

            if (type.Equals("Movie", StringComparison.OrdinalIgnoreCase) ||
                type.Equals("Series", StringComparison.OrdinalIgnoreCase))
                return JsonSerializer.Deserialize<MovieSeries>(root.GetRawText(), options);

            throw new JsonException("Unbekannter media_type: " + type);
        }

        //deserialisieren


        //serialisieren
        public override void Write(Utf8JsonWriter writer, MediaEntity value, JsonSerializerOptions options)
        {
            switch (value)
            {
                case Game game:
                    JsonSerializer.Serialize(writer, game, options);
                    break;
                case MovieSeries movie:
                    JsonSerializer.Serialize(writer, movie, options);
                    break;
                default:
                    throw new NotSupportedException("Unbekannter Medientyp.");
            }
        }
    }
}
