using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reviewapp.undo_stack
{
    public class LikeNodeBL
    {
        public LikeActionBL Data { get; set; }
        public LikeNodeBL Next { get; set; }

        public LikeNodeBL(LikeActionBL data)
        {
            Data = data;
            Next = null;
        }
    }
}
