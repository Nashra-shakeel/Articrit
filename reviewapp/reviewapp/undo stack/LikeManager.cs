using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using reviewapp.reviews.DL;
using reviewapp.reviews.UI;

namespace reviewapp.undo_stack
{
    public static class LikeManager
    {
        private static LikeStackDL undoStack = new LikeStackDL();
        private static bookQueueDL postQueue;

        public static void Initialize(bookQueueDL queue)
        {
            postQueue = queue;
        }

        public static void PushLikeAction(bookReviewBL post, bool wasLiked, int previousLikeCount)
        {
            LikeActionBL action = new LikeActionBL(
                post.BookReviewID,
                SessionManager.userid(),
                wasLiked,
                previousLikeCount,
                post.Title,
                post.username
            );
            undoStack.Push(action);
        }

        public static void UndoLastAction()
        {
            if (undoStack.IsEmpty())
            {
                MessageBox.Show("No actions to undo!");
                return;
            }

            if (postQueue == null)
            {
                MessageBox.Show("LikeManager not initialized with postQueue!");
                return;
            }

            LikeActionBL action = undoStack.Pop();
            int currentLikeCount = GetCurrentLikeCount(action.PostTitle, action.Username);
            int newLikeCount;
            if (action.WasLiked)
            {
                newLikeCount = currentLikeCount - 1;
            }
            else
            {
                newLikeCount = currentLikeCount + 1;
            }

            if (newLikeCount < 0) newLikeCount = 0;


            bool success = postQueue.UpdatePostLikes(action.PostTitle, action.Username, newLikeCount);
            if (success)
            {
                PostDeleteManager.RefreshAllUI();
            }
        }

        private static int GetCurrentLikeCount(string title, string username)
        {
            try
            {
                string query = $"SELECT br.likes FROM bookreview br INNER JOIN users u ON br.user_ID = u.userID WHERE br.title = '{title}' AND u.username = '{username}' LIMIT 1";
                var reader = DatabaseHelper.Instance.getData(query);

                if (reader.Read())
                {
                    int currentLikes = reader.GetInt32(0);
                    reader.Close();
                    return currentLikes;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting current like count: {ex.Message}");
            }
            return 0;
        }
    }
}
