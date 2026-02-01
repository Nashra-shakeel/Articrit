using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reviewapp.reviews.BL
{
    internal class CommentNodeBL
    {
        public CommentBL data;
        public CommentNodeBL next;

        public CommentNodeBL(CommentBL x)
        {
            data = x;
            next = null;
        }
    }
}
