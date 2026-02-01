using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using reviewapp.reviews.BL;
using System.Windows.Forms;
using System.Collections;

namespace reviewapp.reviews.DL
{

    internal class StackDL
    {
        private StackNodeBL top;
        private bookNodeBL head;

        public StackDL()
        {
            top = null;
        }
        ~StackDL()
        {
            Clear();
        }

        public bool IsEmpty()
        {
            return top == null;
        }

        public void Push(bookReviewBL item)
        {
            StackNodeBL newNode = new StackNodeBL(item);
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

            StackNodeBL temp = top;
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
            MessageBox.Show("Stack Cleared.");
        }
    }
}
