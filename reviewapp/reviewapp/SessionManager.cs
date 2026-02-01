using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace reviewapp
{
    public static class SessionManager
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static string Email { get; set; }
        public static int userid()
        {
            string query = $"SELECT userID FROM users WHERE username = '{Username}'";
            var reader = DatabaseHelper.Instance.getData(query);
            if (reader.Read())
            {
                int userId = reader.GetInt32(0);
                return userId;
            }
            return 0;
        }
    }
}
