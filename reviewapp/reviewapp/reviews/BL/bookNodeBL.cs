using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reviewapp
{
    internal class bookNodeBL
    {
        public bookReviewBL data;
        public bookNodeBL next;

        public bookNodeBL(bookReviewBL value)
        {
            data = value;
            next = null;
        }
    }

}
