using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reviewapp.users.BL
{
    public class friendNodeBL
    {
        public int FollowerId { get; set; }
        public int FollowingId { get; set; }
        public friendNodeBL Next { get; set; }

        public friendNodeBL(int followerId, int followingId)
        {
            FollowerId = followerId;
            FollowingId = followingId;
            Next = null;
        }
    }
}
