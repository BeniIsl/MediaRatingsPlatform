using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaRatingsPlatform.DataAccessLayer
{
    public class EnumHelper
    {
        public static T[] StringsToEnumArray<T>(List<string> strings) where T : struct, Enum
        {
            return strings.ConvertAll(s => Enum.Parse<T>(s)).ToArray();
        }
    }
}
