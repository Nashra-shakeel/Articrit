using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using reviewapp.users.DL;

namespace reviewapp
{
    public class userBL
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Bio { get; set; }
        public static DateTime LastUsernameChange { get; set; }
        public int Followers { get; set; }
        public int Following { get; set; }
        public static userLL UserList = new userLL();
        public bool IsFollowing { get; set; }
        public bool IsFollower {  get; set; }
        public bool IsFriend {  get; set; }

        public userBL() { }
        static userBL()
        {
            UserList.LoadFromDatabase();
        }
        public userBL(int userId, string username, string password, string email, string bio, DateTime lastUsernameChange, int followers, int following)
        {
            UserId = userId;
            Username = username;
            Password = password;
            Email = email;
            Bio = bio;
            LastUsernameChange = lastUsernameChange;
            Followers = followers;
            Following = following;
        }
        public userBL(int userId, string username, string password, string email, string bio, DateTime lastUsernameChange)
        {
            UserId = userId;
            Username = username;
            Password = password;
            Email = email;
            Bio = bio;
            LastUsernameChange = lastUsernameChange;
        }
        public userBL(int userId, string username, string password, string email, string bio)
        {
            UserId = userId;
            Username = username;
            Password = password;
            Email = email;
            Bio = bio;
        }

        public userBL(string bio)
        {
            Bio = bio;
        }

        public userBL(string username, string password, string email, string bio)
        {
            Username = username;
            Password = password;
            Email = email;
            Bio = bio;
        }
        public bool CanChangeUsername()
        {
            if (LastUsernameChange == DateTime.MinValue) // Never changed before
            {
                return true;
            }

            TimeSpan timeSinceLastChange = DateTime.Now - LastUsernameChange;
            return timeSinceLastChange.TotalDays >= 14;

        }
        public int DaysUntilNextUsernameChange()
        {
            if (LastUsernameChange == DateTime.MinValue)
                return 0;

            TimeSpan timeSinceLastChange = DateTime.Now - LastUsernameChange;
            int daysRemaining = 14 - (int)timeSinceLastChange.TotalDays;
            return Math.Max(0, daysRemaining);
        }
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
