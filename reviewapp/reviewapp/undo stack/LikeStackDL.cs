using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using reviewapp.reviews.BL;
using System.Windows.Forms;

namespace reviewapp.undo_stack
{
    internal class LikeStackDL
    {
        private LikeNodeBL top;

        public LikeStackDL()
        {
            top = null;
        }

        public bool IsEmpty()
        {
            return top == null;
        }

        public void Push(LikeActionBL item)
        {
            LikeNodeBL newNode = new LikeNodeBL(item);
            newNode.Next = top;
            top = newNode;
        }

        public LikeActionBL Pop()
        {
            if (IsEmpty())
            {
                MessageBox.Show("Stack Underflow!");
                return null;
            }

            LikeNodeBL temp = top;
            LikeActionBL item = temp.Data;
            top = top.Next;
            return item;
        }

        public LikeActionBL Peek()
        {
            if (IsEmpty())
            {
                MessageBox.Show("Stack is empty!");
                return null;
            }
            return top.Data;
        }
    }
}
