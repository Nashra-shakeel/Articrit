using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reviewapp
{
    public class PostNodeBL
    {
        public bookReviewBL Data { get; set; }
        public PostNodeBL Next { get; set; }

        public PostNodeBL(bookReviewBL data)
        {
            Data = data;
            Next = null;
        }
    }
}
