using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reviewapp.reviews.BL
{
    public class CommentBL
    {
        public int PostID { get; set; }
        public string CommentText { get; set; }
        public string Username { get; set; }

        public CommentBL( int postID, string commentText, string username)
        {
            PostID = postID;
            CommentText = commentText;
            Username = username;
        }
    }
}
