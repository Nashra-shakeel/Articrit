using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace reviewapp.reviews.DL
{
    public class bookQueueDL
    {
        private bookLL list;

        public bookQueueDL()
        {
            list = new bookLL();
        }
        ~bookQueueDL()
        {
            ClearQueue();
        }
        public void ClearQueue()
        {
            list = new bookLL();
            list.ClearList();
        }
        public bool Enqueue(bookReviewBL item)
        {
            list.InsertAtEnd(item);
            bool check = bookDatabaseHelperDL.Insert(item);
            return check;
        }
        public void EnqueueQueue(bookReviewBL item)
        {
            list.InsertAtEnd(item);
        }
        public List<bookReviewBL> GetAllPosts()
        {
            List<bookReviewBL> allPosts = new List<bookReviewBL>();
            return list.GetAllItems();
        }
        public List<bookReviewBL> GetAllPostsReverse()
        {
            return list.GetAllItemsReverse();
        }
        public bool UpdatePostLikes(string title, string username, int newLikeCount)
        {
            MessageBox.Show($"UpdatePostLikes called: Title='{title}', Username='{username}', NewLikeCount={newLikeCount}");
            string selectQuery = $"SELECT br.bookReviewID FROM bookreview br INNER JOIN users u ON br.user_ID = u.userID WHERE br.title = '{title}' AND u.username = '{username}' LIMIT 1";
            var reader = DatabaseHelper.Instance.getData(selectQuery);

            if (reader.Read())
            {
                int bookReviewID = reader.GetInt32(0);
                reader.Close();

                string updateQuery = $"UPDATE bookreview SET likes = {newLikeCount} WHERE bookReviewID = {bookReviewID}";
                var result = DatabaseHelper.Instance.Update(updateQuery);

                MessageBox.Show($"Database update: {result} rows affected");

                if (result > 0)
                {
                    bookNodeBL temp = list.GetHead();
                    while (temp != null)
                    {
                        if (temp.data.BookReviewID == bookReviewID)
                        {
                            temp.data.likes = newLikeCount;
                            return true;
                        }
                        temp = temp.next;
                    }
                    return true;
                }
            }
            else
            {
                reader.Close();
                MessageBox.Show($"❌ No post found in database");
            }
            return false;
        }

        public bool EditPost(int bookReviewId, string newTitle, string newAuthor, string newGenre, int newRating, string newThoughts, string newFavouriteQuote)
        {
            try
            {
                string query = $"UPDATE bookreview SET title = '{newTitle}', author = '{newAuthor}', genre = '{newGenre}', rating = {newRating}, thoughts = '{newThoughts}', favourite_quote = '{newFavouriteQuote}' WHERE bookReviewID = {bookReviewId}";
                int rowsAffected = DatabaseHelper.Instance.Update(query);

                if (rowsAffected > 0)
                {
                    bookNodeBL temp = list.GetHead();

                    while (temp != null)
                    {
                        if (temp.data.BookReviewID == bookReviewId)
                        {
                            temp.data.Title = newTitle;
                            temp.data.Author = newAuthor;
                            temp.data.Genre = newGenre;
                            temp.data.Rating = newRating;
                            temp.data.Thoughts = newThoughts;
                            temp.data.FavouriteQuote = newFavouriteQuote;
                            break; 
                        }
                        temp = temp.next;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing post: {ex.Message}");
            }
            return false;
        }
        public bool DeletePost(int bookReviewId)
        {
            try
            {
                string query = $"DELETE FROM bookreview WHERE bookReviewID = {bookReviewId}";
                int rowsAffected = DatabaseHelper.Instance.Update(query);

                if (rowsAffected > 0)
                {
                    bookNodeBL temp = list.GetHead();
                    bookNodeBL prev = null;

                    while (temp != null)
                    {
                        if (temp.data.BookReviewID == bookReviewId)
                        {
                            if (prev != null)
                            {
                                prev.next = temp.next;
                            }
                            else
                            {
                                list = new bookLL();
                            }
                            return true;
                        }
                        prev = temp;
                        temp = temp.next;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting post: {ex.Message}");
            }
            return false;
        }

        public int CountUserReviews(string username)
        {
            int count = 0;
            bookNodeBL current = list.GetHead();

            while (current != null)
            {
                if (current.data.username == username)
                {
                    count++;
                }
                current = current.next;
            }

            return count;
        }
        public List<bookReviewBL> SearchPostsByKeyword(string keyword)
        {
            List<bookReviewBL> results = new List<bookReviewBL>();
            bookNodeBL current = list.GetHead();

            while (current != null)
            {
                // Search in title, author, thoughts, or genre
                if (current.data.Title.ToLower().Contains(keyword.ToLower()) ||
                    current.data.Author.ToLower().Contains(keyword.ToLower()) ||
                    current.data.Thoughts.ToLower().Contains(keyword.ToLower()) ||
                    current.data.Genre.ToLower().Contains(keyword.ToLower()))
                {
                    results.Add(current.data);
                }
                current = current.next;
            }

            return results;
        }
        public bool DeletePostFromListOnly(int bookReviewId)
        {
            try
            {
                bookNodeBL temp = list.GetHead();
                bookNodeBL prev = null;

                while (temp != null)
                {
                    if (temp.data.BookReviewID == bookReviewId)
                    {
                        if (prev != null)
                        {
                            prev.next = temp.next;
                        }
                        else
                        {
                            list.SetHead(temp.next);
                        }
                        return true;
                    }
                    prev = temp;
                    temp = temp.next;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing post from list: {ex.Message}");
                return false;
            }
        }

        public bool RestorePostToList(bookReviewBL post)
        {
            try
            {
                if (!IsPostInList(post.BookReviewID))
                {
                    list.InsertAtEnd(post);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error restoring post to list: {ex.Message}");
                return false;
            }
        }

        public bool PermanentDeleteFromDatabase(int bookReviewId)
        {
            try
            {
                string query = $"DELETE FROM bookreview WHERE bookReviewID = {bookReviewId}";
                int rowsAffected = DatabaseHelper.Instance.Update(query);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error permanently deleting post: {ex.Message}");
                return false;
            }
        }

        private bool IsPostInList(int bookReviewId)
        {
            bookNodeBL temp = list.GetHead();
            while (temp != null)
            {
                if (temp.data.BookReviewID == bookReviewId)
                {
                    return true;
                }
                temp = temp.next;
            }
            return false;
        }
        public static List<bookReviewBL> QuickSortByLikes(List<bookReviewBL> posts)
        {
            if (posts.Count <= 1)
            {
                return posts;
            }

            bookReviewBL pivot = posts[posts.Count / 2];

            List<bookReviewBL> less = new List<bookReviewBL>();
            List<bookReviewBL> equal = new List<bookReviewBL>();
            List<bookReviewBL> greater = new List<bookReviewBL>();

            foreach (bookReviewBL post in posts)
            {
                if (post.likes > pivot.likes)
                {

                    less.Add(post);
                }
                else if (post.likes < pivot.likes)
                {

                    greater.Add(post);
                }
                else
                {

                    equal.Add(post);
                }
            }

            List<bookReviewBL> sorted = new List<bookReviewBL>();
            sorted.AddRange(QuickSortByLikes(less));
            sorted.AddRange(equal);
            sorted.AddRange(QuickSortByLikes(greater));

            return sorted;
        }
    }
}
