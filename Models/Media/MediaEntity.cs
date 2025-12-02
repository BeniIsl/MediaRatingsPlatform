using MediaRatingsPlatform.Models.Media.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MediaRatingsPlatform.Models.Media
{
    public class MediaEntity
    {
        public int Id { get; set; }
        [JsonPropertyName("user_name")]
        public string userName { get; set; }

        [JsonPropertyName("titel")]
        public string titel { get; set; }

        [JsonPropertyName("description")]
        public string description { get; set; }

        [JsonPropertyName("media_type")]
        public EMediaTypes mediaType { get; set; }

        [JsonPropertyName("release_year")]
        public int releaseYear { get; set; }

        [JsonPropertyName("age_restriction")]
        public int ageRestriction { get; set; }
    }
}
