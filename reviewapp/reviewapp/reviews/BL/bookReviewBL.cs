using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reviewapp
{
    public class bookReviewBL
    {
        public int BookReviewID { get; set; }
        public string Title { get; set; }
        public string Author {  get; set; }
        public string Genre { get; set; }
        public int Rating { get; set; }
        public string Thoughts { get; set; }
        public string FavouriteQuote { get; set; }
        public int likes { get; set; }
        public string username {  get; set; }
        public bookReviewBL(int bookReviewID, string title, string author, string genre, int rating, string thoughts, string favouriteQuote, int likes, string username)
        {
            BookReviewID = bookReviewID;
            Title = title;
            Author = author;
            Genre = genre;
            Rating = rating;
            Thoughts = thoughts;
            FavouriteQuote = favouriteQuote;
            this.likes = likes;
            this.username = username;
        }
        public bookReviewBL(string title, string author, string genre, int rating, string thoughts, string favouriteQuote, string username)
        {
            Title = title;
            Author = author;
            Genre = genre;
            Rating = rating;
            Thoughts = thoughts;
            FavouriteQuote = favouriteQuote;
            this.username = username;
        }
       
    }
}
