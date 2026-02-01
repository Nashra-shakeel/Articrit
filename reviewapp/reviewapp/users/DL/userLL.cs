using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using reviewapp.users.BL;

namespace reviewapp.users.DL
{
    public class userLL
    {
        private userNodeBL head;
        private int count;


        public userLL()
        {
            head = null;
            count = 0;
        }

        public void AddUser(userBL user)
        {
            userNodeBL newNode = new userNodeBL(user);

            if (head == null)
            {
                head = newNode;
            }
            else
            {
                userNodeBL current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            count++;
        }
        public userBL FindUserByUsername(string username)
        {

            userNodeBL current = head;
            int searchCount = 0;

            while (current != null)
            {
                searchCount++;
                if (string.Equals(current.User.Username, username, StringComparison.OrdinalIgnoreCase))
                {
                    return current.User;
                }
                current = current.Next;
            }
            return null;
        }
        public userBL FindUserByEmail(string email)
        {
            userNodeBL current = head;
            while (current != null)
            {
                if (current.User.Email == email)
                    return current.User;
                current = current.Next;
            }
            return null;
        }

        public userBL FindUserById(int userId)
        {
            userNodeBL current = head;
            while (current != null)
            {
                if (current.User.UserId == userId)
                    return current.User;
                current = current.Next;
            }
            return null;
        }
        public bool RemoveUser(string username)
        {
            if (head == null) return false;

            if (head.User.Username == username)
            {
                head = head.Next;
                count--;
                return true;
            }

            userNodeBL current = head;
            while (current.Next != null)
            {
                if (current.Next.User.Username == username)
                {
                    current.Next = current.Next.Next;
                    count--;
                    return true;
                }
                current = current.Next;
            }
            return false;
        }
        public List<userBL> GetAllUsers()
        {
            List<userBL> users = new List<userBL>();
            userNodeBL current = head;
            while (current != null)
            {
                users.Add(current.User);
                current = current.Next;
            }
            return users;
        }
        public void LoadFromDatabase()
        {
            head = null;
            count = 0;

            string query = "SELECT userID, username, password, email, bio, lastUsernameChange,followers,following FROM users";
            var reader = DatabaseHelper.Instance.getData(query);

            int loadedCount = 0;
            while (reader.Read())
            {
                int userId = reader.GetInt32("userID");
                string username = reader.GetString("username");
                string password = reader.GetString("password");
                string email = reader.GetString("email");
                string bio = reader.IsDBNull(reader.GetOrdinal("bio")) ? "" : reader.GetString("bio");
                DateTime lastUsernameChange = DateTime.MinValue;
                if (!reader.IsDBNull(reader.GetOrdinal("lastUsernameChange")))
                {
                    lastUsernameChange = reader.GetDateTime("lastUsernameChange");
                }

                int followers = reader.IsDBNull(reader.GetOrdinal("followers")) ? 0 : reader.GetInt32("followers");
                int following = reader.IsDBNull(reader.GetOrdinal("following")) ? 0 : reader.GetInt32("following");

                userBL user = new userDL(userId, username, password, email, bio, lastUsernameChange, followers, following);
                AddUser(user);
                loadedCount++;
            }
            reader.Close();
        }
        public int CountUserFollowers(string username)
        {
            userBL user = FindUserByUsername(username);
            if (user != null)
            {
                friendLL friends = new friendLL();
                friends.LoadFromDatabase();
                return friends.GetFollowerCount(user.UserId);
            }
            return 0;
        }

        public int CountUserFollowing(string username)
        {
            userBL user = FindUserByUsername(username);
            if (user != null)
            {
                friendLL friends = new friendLL();
                friends.LoadFromDatabase();
                return friends.GetFollowingCount(user.UserId);
            }
            return 0;
        }
    }
}
