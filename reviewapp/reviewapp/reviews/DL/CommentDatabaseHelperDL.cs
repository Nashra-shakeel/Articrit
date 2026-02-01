using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using reviewapp.reviews.BL;

namespace reviewapp.reviews.DL
{
    internal class CommentDatabaseHelperDL
    {
        public static bool Insert(CommentBL comment)
        {
            string query = $"INSERT INTO comments (postID, comment, username) VALUES ({comment.PostID}, '{comment.CommentText}', '{comment.Username}')";
            var result = DatabaseHelper.Instance.Update(query);
            return result > 0;
        }

        public static void LoadCommentsFromDatabase(CommentQueueDL targetQueue, int postID)
        {
            string query = $"SELECT postID, comment, username FROM comments WHERE postID = {postID} ORDER BY commentID ASC";
            var reader = DatabaseHelper.Instance.getData(query);

            while (reader.Read())
            {
                CommentBL comment = new CommentBL(
                    postID: reader.GetInt32(0),
                    commentText: reader.GetString(1),
                    username: reader.GetString(2)
                );
                targetQueue.Enqueue(comment);
            }
            reader.Close();
        }
    }
}
