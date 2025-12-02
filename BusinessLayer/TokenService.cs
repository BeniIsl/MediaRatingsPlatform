using MediaRatingsPlatform.Models.User;

namespace BusinessLayer
{
    internal class TokenService
    {
        public static Dictionary<string, UserEntity> ActiveTokens = new Dictionary<string, UserEntity>();

        public static string GenerateToken(UserEntity user)
        {
            string token = Guid.NewGuid().ToString();

           
            ActiveTokens[token] = user;

            return token;
        }

        public static bool ValidateToken(string token)
        {
            return ActiveTokens.ContainsKey(token);
        }

        public static UserEntity? GetUserFromToken(string token)
        {
            if (ActiveTokens.TryGetValue(token, out var user))
                return user;

            return null;
        }
    }
}
