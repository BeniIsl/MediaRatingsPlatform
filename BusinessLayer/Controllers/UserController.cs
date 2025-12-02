using BusinessLayer;
using DataAccessLayer;
using MediaRatingsPlatform.DataAccessLayer.Repositories;
using MediaRatingsPlatform.Models.User;
using System.Net;
using System.Security.Cryptography;

namespace MediaRatingsPlatform.BusinessLayer.Controllers
{
    public class UserController
    {
        private static UserRepository userRepository = new UserRepository();

        public static void TestDBConnection(HttpListenerContext context)
        {
            try
            {
                new DBConection();
                string text = "Server läuft ";
                ControllerHelper.SendOutputText(context, text, 200);
            }
            catch (Exception ex)
            {
                string text = "Server läuft nicht";
                ControllerHelper.SendOutputText(context, text, 500);
            }
        }

        public static void LogIn(HttpListenerContext context)
        {
            UserEntity user = JsonToUser(context);

            if (userRepository.UserCheck(user))
            {
                string token = TokenService.GenerateToken(user);
                ControllerHelper.SendOutputText(context, token, 200);
            }
            else
            {
                string text = "Falsches Passwort oder Username";
                ControllerHelper.SendOutputText(context, text, 400);
            }
        }

        public static void Register(HttpListenerContext context)
        {
            UserEntity user = JsonToUser(context);
            if (userRepository.DoesUsernameExists(user))
            {
                string text = "Username bereits vergeben";
                ControllerHelper.SendOutputText(context, text, 406);
            }
            else
            {
                userRepository.AddUser(user);
                string token = TokenService.GenerateToken(user);
                ControllerHelper.SendOutputText(context, token, 201);
            }
        }

        public static void GetAllUserConsole(HttpListenerContext context)
        {

            var allUsers = userRepository.GetAllUsers(); 
            foreach (var user in allUsers)
            {
                Console.WriteLine($"Id: {user.Id}, Username: {user.username}, Password: {user.password}");
            }
            context.Response.OutputStream.Close();
            context.Response.StatusCode = 200;
        }

        //Hilfsmethoden

        private static UserEntity JsonToUser(HttpListenerContext context)
        {
            StreamReader reader = new StreamReader(context.Request.InputStream);
            string body = reader.ReadToEnd();

            // Body enthält z. B. { "Username": "Max", "Password": "1234" }
            UserEntity user = System.Text.Json.JsonSerializer.Deserialize<UserEntity>(body);

            return user;
        }
    }
}
