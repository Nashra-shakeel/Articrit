using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using reviewapp.reviews.DL;
using reviewapp.reviews.UI;

namespace reviewapp
{
    public static class PostDeleteManager
    {
        private static PostStackDL deletedStack = new PostStackDL();
        private static bookQueueDL postQueue;
        public static void Initialize(bookQueueDL queue)
        {
            postQueue = queue;
        }
        public static bool DeletePost(bookReviewBL post)
        {
            try
            {
                deletedStack.Push(post);
                bool success = postQueue.DeletePostFromListOnly(post.BookReviewID);

                if (success)
                {
                    return true;
                }
                else
                {
                    deletedStack.Pop();
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting post: {ex.Message}");
                return false;
            }
        }
        public static bool RestoreLastPost()
        {
            if (deletedStack.IsEmpty())
            {
                MessageBox.Show("No posts to restore!");
                return false;
            }

            bookReviewBL post = deletedStack.Pop();
            if (post != null)
            {
                bool success = postQueue.RestorePostToList(post);
                if (success)
                {
                    RefreshAllUI();
                    MessageBox.Show("Post restored successfully!");
                    return true;
                }
                else
                {
                    deletedStack.Push(post);
                    return false;
                }
            }
            return false;
        }
        public static void PermanentDeleteAll()
        {
            while (!deletedStack.IsEmpty())
            {
                bookReviewBL post = deletedStack.Pop();
                if (post != null)
                {
                    postQueue.PermanentDeleteFromDatabase(post.BookReviewID);
                }
            }
            MessageBox.Show("All deleted posts permanently removed from database.");
        }
        public static void RefreshAllUI()
        {
            Application.OpenForms.OfType<Feed1>().FirstOrDefault()?.RefreshPosts();
            Application.OpenForms.OfType<Profile>().FirstOrDefault()?.LoadUserBookReviews();
            Application.OpenForms.OfType<trendingPosts>().FirstOrDefault()?.RefreshPosts();
            Application.OpenForms.OfType<Searching>().FirstOrDefault()?.RefreshResults();
        }
    }
}