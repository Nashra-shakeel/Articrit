using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using reviewapp.reviews.BL;

namespace reviewapp.undo_stack
{
    public class NSnodeBL
    {
        public FormDataBL Data { get; set; }
        public NSnodeBL Next { get; set; }

        public NSnodeBL(FormDataBL data)
        {
            Data = data;
            Next = null;
        }
    }
}
