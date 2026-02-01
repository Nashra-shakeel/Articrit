using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace reviewapp
{
    internal class PostStackDL
    {
        private PostNodeBL top;

        public PostStackDL()
        {
            top = null;
        }
        ~PostStackDL()
        {
            Clear();
        }

        public bool IsEmpty()
        {
            return top == null;
        }

        public void Push(bookReviewBL item)
        {
            PostNodeBL newNode = new PostNodeBL(item);
            newNode.Next = top;
            top = newNode;
        }

        public bookReviewBL Pop()
        {
            if (IsEmpty())
            {
                MessageBox.Show("Stack Underflow!");
                return null;
            }

            PostNodeBL temp = top;
            bookReviewBL item = temp.Data;
            top = top.Next;
            return item;
        }



        public void Clear()
        {
            while (!IsEmpty())
            {
                Pop();
            }
        }
    }
}
