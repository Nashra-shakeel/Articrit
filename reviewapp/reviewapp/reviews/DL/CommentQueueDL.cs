using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using reviewapp.reviews.BL;

namespace reviewapp.reviews.DL
{
    internal class CommentQueueDL
    {
        private CommentLL list;

        public CommentQueueDL()
        {
            list = new CommentLL();
        }
        ~CommentQueueDL()
        {
            ClearQueue();
        }


        public bool Enqueue(CommentBL comment)
        {
            list.InsertAtEnd(comment);
            return CommentDatabaseHelperDL.Insert(comment);
        }

        public void ClearQueue()
        {

            list = new CommentLL();
            list.ClearList();
        }
    }
}
