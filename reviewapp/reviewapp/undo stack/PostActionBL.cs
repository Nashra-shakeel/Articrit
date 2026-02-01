using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reviewapp.undo_stack
{
    public class PostActionBL
    {
        public int PostId { get; set; }
        public bookReviewBL Post { get; set; }
        public string OriginalLocation { get; set; }
        public DateTime Timestamp { get; set; }
        public bool WasDeleted { get; set; }

        public PostActionBL()
        {
            Timestamp = DateTime.Now;
        }

        public PostActionBL(int postId, bookReviewBL post, string originalLocation, bool wasDeleted)
        {
            PostId = postId;
            Post = post;
            OriginalLocation = originalLocation;
            WasDeleted = wasDeleted;
            Timestamp = DateTime.Now;
        }
    }
}
