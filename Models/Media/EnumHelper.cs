using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaRatingsPlatform.Models.Media
{
    public static class EnumHelper
    {
        public static List<T> StringsToEnumArray<T>(List<string> values) where T : struct, Enum
        {
            return values
                .Where(v => Enum.TryParse<T>(v, true, out _))
                .Select(v => Enum.Parse<T>(v, true))
                .ToList();
        }
    }
}
