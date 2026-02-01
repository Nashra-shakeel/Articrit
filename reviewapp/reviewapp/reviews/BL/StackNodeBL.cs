using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reviewapp.reviews.BL
{
    internal class StackNodeBL
    {
        public bookReviewBL Data { get; set; }
        public StackNodeBL Next { get; set; }

        public StackNodeBL(bookReviewBL data)
        {
            Data = data;
            Next = null;
        }
    }
}
