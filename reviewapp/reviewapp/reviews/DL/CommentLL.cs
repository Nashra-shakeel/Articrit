using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using reviewapp.reviews.BL;

namespace reviewapp.reviews.DL
{
    internal class CommentLL
    {
        private CommentNodeBL head;

        public CommentLL()
        {
            head = null;
        }
        public void ClearList()
        {
            head = null;
        }

        public CommentNodeBL InsertAtEnd(CommentBL x)
        {
            CommentNodeBL newNode = new CommentNodeBL(x);

            if (head == null)
            {
                head = newNode;
                return head;
            }

            CommentNodeBL temp = head;
            while (temp.next != null)
            {
                temp = temp.next;
            }
            temp.next = newNode;
            return head;
        }
    }
}
