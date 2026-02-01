using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using reviewapp.users.BL;
using reviewapp.users.DL;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace reviewapp
{
    public class userDL : userBL
    {
        public userDL(string username, string password, string email, string bio) : base(username, password, email, bio)
        {
        }

        public userDL(string bio) : base(bio)
        {
        }

        public userDL(int userId, string username, string password, string email, string bio) : base(userId, username, password, email, bio)
        {
        }
        public userDL(int userId, string username, string password, string email, string bio, DateTime lastDate) : base(userId, username, password, email, bio, LastUsernameChange)
        {
        }
        public userDL(int userId, string username, string password, string email, string bio, DateTime lastDate,int followers,int following) : base(userId, username, password, email, bio, LastUsernameChange,followers,following)
        {
        }
        public bool Signup()
        {
            if (UserList.FindUserByUsername(Username) != null)
            {
                return false;

            }

            string hashedPassword = HashPassword(Password);
            string query = $"INSERT INTO users (username, password, email, bio) VALUES ('{Username}', '{hashedPassword}', '{Email}', '{Bio}')";
            int rowsAffected = DatabaseHelper.Instance.Update(query);

            if (rowsAffected > 0)
            {
                string getIdQuery = $"SELECT userID FROM users WHERE username = '{Username}'";
                var reader = DatabaseHelper.Instance.getData(getIdQuery);

                if (reader.Read())
                {
                    int newUserId = reader.GetInt32("userID");
                    reader.Close();

                    userBL newUser = new userDL(newUserId, Username, hashedPassword, Email, Bio);
                    UserList.AddUser(newUser);
                    return true;
                }
                reader.Close();
            }
            return false;
        }

        public int Signin()
        {
            userBL user = UserList.FindUserByUsername(Username);
            if (user != null)
            {
                string hashedPassword = HashPassword(Password);
                if (user.Password == hashedPassword)
                {
                    return user.UserId;
                }
            }
            return -1;
        }

        public bool ForgotPass()
        {
            userBL user = UserList.FindUserByUsername(Username);
            if (user != null)
            {
                string hashedPassword = HashPassword(Password);

                string query = $"UPDATE users SET password='{hashedPassword}' WHERE username = '{Username}'";
                int rowsAffected = DatabaseHelper.Instance.Update(query);

                if (rowsAffected > 0)
                {
                    userDL updatedUser = (userDL)user;
                    updatedUser.Password = hashedPassword;
                    return true;
                }
            }
            return false;
        }

        public bool AddBio()
        {
            userBL user = UserList.FindUserByUsername(SessionManager.Username);

            if (user != null)
            {
                string query = $"UPDATE users SET bio='{Bio}' WHERE username = '{SessionManager.Username}'";
                int rowsAffected = DatabaseHelper.Instance.Update(query);

                if (rowsAffected > 0)
                {
                    userDL updatedUser = (userDL)user;
                    updatedUser.Bio = Bio;
                    return true;
                }
            }
            return false;
        }

        public string GetBio()
        {
            userBL user = UserList.FindUserById(SessionManager.userid());
            return user?.Bio ?? "";
        }

        public bool DeleteUser()
        {
            userBL user = UserList.FindUserById(SessionManager.userid());
            if (user != null)
            {
                string query = $"DELETE FROM users WHERE userID='{SessionManager.userid()}'";
                int rowsAffected = DatabaseHelper.Instance.Update(query);

                if (rowsAffected > 0)
                {
                    return UserList.RemoveUser(user.Username);
                }
            }
            return false;
        }

        public bool UsernameExists()
        {
            return UserList.FindUserByUsername(Username) != null;
        }


        public bool EmailExists()
        {
            return UserList.FindUserByEmail(Email) != null;
        }

        public static string GetPasswordByUsernameAndEmail(string username, string email)
        {
            userBL user = UserList.FindUserByUsername(username);
            if (user != null && user.Email == email)
            {
                return user.Password;
            }
            return "";
        }

        public static bool ValidEmail(string email)
        {
            int atCount = 0;
            int atIndex = -1;

            for (int i = 0; i < email.Length; i++)
            {
                if (email[i] == '@')
                {
                    atCount++;
                    atIndex = i;
                }
            }

            return atCount == 1 && atIndex != 0 && atIndex != email.Length - 1;
        }

        public static bool ValidPass(string password)
        {
            bool hasUpper = false, hasLower = false, hasDigit = false, hasSpecial = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
            }

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }

        public static string GetHashed(string pass)
        {
            return HashPassword(pass);
        }
        public bool UpdateBio(string newBio)
        {
            try
            {
                string query = $"UPDATE users SET bio = '{newBio}' WHERE userID = {UserId}";
                int rowsAffected = DatabaseHelper.Instance.Update(query);

                if (rowsAffected > 0)
                {
                    this.Bio = newBio;
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating bio: {ex.Message}");
            }
            return false;
        }

        public bool UpdateEmail(string newEmail)
        {
            try
            {
                if (UserList.FindUserByEmail(newEmail) != null && newEmail != this.Email)
                {
                    MessageBox.Show("Email already exists!");
                    return false;
                }

                if (!ValidEmail(newEmail))
                {
                    MessageBox.Show("Invalid email format!");
                    return false;
                }

                string query = $"UPDATE users SET email = '{newEmail}' WHERE userID = {UserId}";
                int rowsAffected = DatabaseHelper.Instance.Update(query);

                if (rowsAffected > 0)
                {
                    this.Email = newEmail;
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating email: {ex.Message}");
            }
            return false;
        }
        public bool UpdateUsername(string newUsername)
        {
            try
            {
                if (!CanChangeUsername())
                {
                    int daysRemaining = DaysUntilNextUsernameChange();
                    MessageBox.Show($"You can change your username in {daysRemaining} days.");
                    return false;
                }
                if (UserList.FindUserByUsername(newUsername) != null)
                {
                    MessageBox.Show("Username already exists!");
                    return false;
                }

                string query = $"UPDATE users SET username = '{newUsername}', lastUsernameChange = '{DateTime.Now:yyyy-MM-dd}' WHERE userID = {UserId}";
                int rowsAffected = DatabaseHelper.Instance.Update(query);

                if (rowsAffected > 0)
                {
                    string oldUsername = this.Username;
                    this.Username = newUsername;
                    LastUsernameChange = DateTime.Now;

                    if (SessionManager.Username == oldUsername)
                    {
                        SessionManager.Username = newUsername;
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating username: {ex.Message}");
            }
            return false;
        }
        public bool ChangePassword(string currentPassword, string newPassword)
        {
            try
            {
                string currentHashedPassword = HashPassword(currentPassword);

                if (this.Password != currentHashedPassword)
                {
                    MessageBox.Show("Current password is incorrect!");
                    return false;
                }

                if (!ValidPass(newPassword))
                {
                    MessageBox.Show("New password does not meet security requirements!\n" +
                                   "Password must contain:\n" +
                                   "- At least one uppercase letter\n" +
                                   "- At least one lowercase letter\n" +
                                   "- At least one digit\n" +
                                   "- At least one special character");
                    return false;
                }
                string newHashedPassword = HashPassword(newPassword);

                string query = $"UPDATE users SET password = '{newHashedPassword}' WHERE userID = {this.UserId}";
                int rowsAffected = DatabaseHelper.Instance.Update(query);

                if (rowsAffected > 0)
                {
                    this.Password = newHashedPassword;
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error changing password: {ex.Message}");
            }
            return false;
        }
        public bool VerifyCurrentPassword(string currentPassword)
        {
            string hashedInput = HashPassword(currentPassword);
            return this.Password == hashedInput;
        }
        public bool FollowUser(string targetUsername)
        {
            try
            {
                userBL targetUser = UserList.FindUserByUsername(targetUsername);
                if (targetUser == null)
                {
                    MessageBox.Show("User not found!");
                    return false;
                }
                if (IsFollowing(SessionManager.userid(), targetUser.UserId))
                {
                    MessageBox.Show("You are already following this user!");
                    return false;
                }
                string insertQuery = $"INSERT INTO friends (userID1, userID2) VALUES ({SessionManager.userid()}, {targetUser.UserId})";
                int insertRows = DatabaseHelper.Instance.Update(insertQuery);

                if (insertRows > 0)
                {
                    string updateTargetQuery = $"UPDATE users SET followers = followers + 1 WHERE userID = {targetUser.UserId}";
                    int targetRows = DatabaseHelper.Instance.Update(updateTargetQuery);
                    string updateCurrentQuery = $"UPDATE users SET following = following + 1 WHERE userID = {SessionManager.userid()}";
                    int currentRows = DatabaseHelper.Instance.Update(updateCurrentQuery);

                    if (targetRows > 0 && currentRows > 0)
                    {
                        targetUser.Followers++;
                        this.Following++;
                        friendLL friend=new friendLL();
                        friend.AddFollow(SessionManager.userid(), targetUser.UserId);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error following user: {ex.Message}");
            }
            return false;
        }
        private bool IsFollowing(int followerId, int followingId)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM friends WHERE userID1 = {followerId} AND userID2 = {followingId}";
                var reader = DatabaseHelper.Instance.getData(query);

                if (reader.Read())
                {
                    int count = reader.GetInt32(0);
                    reader.Close();
                    return count > 0;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking follow status: {ex.Message}");
            }
            return false;
        }

    }
}