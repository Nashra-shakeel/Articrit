using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using reviewapp.reviews.DL;

namespace reviewapp
{
    class bookDatabaseHelperDL
    {
        public static bool Insert(bookReviewBL input)
        {
            string query = $"INSERT INTO bookreview (user_ID,title,genre,rating,favourite_quote,thoughts,author,likes) VALUES ({SessionManager.UserID},'{input.Title}', '{input.Genre}', {input.Rating},'{input.FavouriteQuote}','{input.Thoughts}','{input.Author}',{input.likes})";
            var reader = DatabaseHelper.Instance.Update(query);
            if (reader > 0)
            {
                return true;
            }
            return false;
        }
        public static bool Delete()
        {
            string selectQuery = $"SELECT bookReviewID FROM bookreview WHERE user_ID={SessionManager.UserID} ORDER BY bookReviewID ASC LIMIT 1";
            var reader = DatabaseHelper.Instance.getData(selectQuery);

            if (reader.Read())
            {
                int id = reader.GetInt32(0);
                reader.Close();

                string deleteQuery = $"DELETE FROM bookreview WHERE bookReviewID = {id}";
                DatabaseHelper.Instance.Update(deleteQuery);

                return true;
            }

            reader.Close();
            return false;
        }
        public static void LoadQueueFromDatabase(bookQueueDL targetQueue)
        {
            targetQueue.ClearQueue();
            string query = $"SELECT br.bookReviewID,br.title, br.genre, br.rating, br.favourite_quote, br.thoughts, br.author, COALESCE(br.likes, 0) as likes, u.username FROM bookreview br INNER JOIN users u ON br.user_ID = u.userID ORDER BY br.bookReviewID ASC";
            var reader = DatabaseHelper.Instance.getData(query);

            while (reader.Read())
            {
                bookReviewBL review = new bookReviewBL(
                    bookReviewID: reader.GetInt32(0),
                    title: reader.GetString(1),
                    genre: reader.GetString(2),
                    rating: reader.GetInt32(3),
                    favouriteQuote: reader.GetString(4),
                    thoughts: reader.GetString(5),
                    author: reader.GetString(6),
                    likes: reader.GetInt32(7),
                    username: reader.GetString(8)
                );
                targetQueue.EnqueueQueue(review);
            }
            reader.Close();
        }
    }
}
