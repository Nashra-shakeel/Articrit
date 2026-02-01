using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reviewapp.users.BL
{
    public class userNodeBL
    {
        public userBL User { get; set; }
        public userNodeBL Next { get; set; }

        public userNodeBL(userBL user)
        {
            User = user;
            Next = null;
        }
    }
}
