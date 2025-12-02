using MediaRatingsPlatform.Models.Media.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MediaRatingsPlatform.Models.Media
{
    public class MovieSeries:MediaEntity
    {
        [JsonPropertyName("genre_types")]
        [JsonPropertyOrder(100)]
        public List<EMovieSeries> genreTypes { get; set; } = new List<EMovieSeries>();
    }
}
