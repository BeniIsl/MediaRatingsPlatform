using DataAccessLayer;
using MediaRatingsPlatform.Models.User;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaRatingsPlatform.DataAccessLayer.Repositories
{
    public class UserRepository
    {
        public UserRepository() 
        {
            new DBConection();
        }
        private string _connString = "Host=localhost;Port=5432;Username=postgres;Password=user;Database=postgres";

        public bool DoesUsernameExists(UserEntity user)
        {
            var users = new List<UserEntity>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT id, username, password FROM users", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                // reader.GetString(1) == username
                if (user.username.Equals(reader.GetString(1)))
                {
                    return true;
                }
            }
            return false;
        }

        public bool UserCheck(UserEntity user)
        {
            List<UserEntity> users = GetAllUsers();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT id, username, password FROM users", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                //reader.GetString(2) = passwort
                if (user.username.Equals(reader.GetString(1)) && user.password.Equals(reader.GetString(2)))
                {
                    return true;
                }
            }
            return false;
        }

        public void AddUser(UserEntity user)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            using var cmd = new NpgsqlCommand("INSERT INTO users (username, password) VALUES (@username, @password)", conn);
            cmd.Parameters.AddWithValue("username", user.username);
            cmd.Parameters.AddWithValue("password", user.password);
            cmd.ExecuteNonQuery();
        }

        public List<UserEntity> GetAllUsers()
        {
            var users = new List<UserEntity>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT id, username, password FROM users", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new UserEntity
                {
                    Id = reader.GetInt32(0),
                    username = reader.GetString(1),
                    password = reader.GetString(2)
                });
            }
            return users;
        }
    }

}
