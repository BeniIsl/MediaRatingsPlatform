using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediaRatingsPlatform.Models.User;

namespace MediaRatingsPlatform.Models.Rating
{
    public class RatingEntity
    {
        public int mediaId { get; set; }
        public int userId { get; set; }
        public decimal stars { get; set; }

        public string? comment { get; set; }

        public HashSet<UserEntity> likes = new ();
    }
}
