using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reviewapp.undo_stack
{
    public class LikeActionBL
    {
        public int PostId { get; set; }
        public int UserId { get; set; }
        public bool WasLiked { get; set; }
        public int PreviousLikeCount { get; set; }
        public string PostTitle { get; set; }
        public string Username { get; set; }
        public DateTime Timestamp { get; set; }

        public LikeActionBL()
        {
            Timestamp = DateTime.Now;
        }

        public LikeActionBL(int postId, int userId, bool wasLiked, int previousLikeCount, string postTitle, string username)
        {
            PostId = postId;
            UserId = userId;
            WasLiked = wasLiked;
            PreviousLikeCount = previousLikeCount;
            PostTitle = postTitle;
            Username = username;
            Timestamp = DateTime.Now;
        }
    }
}
