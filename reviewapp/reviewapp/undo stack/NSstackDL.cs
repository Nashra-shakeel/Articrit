using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using reviewapp.reviews.BL;
using System.Windows.Forms;

namespace reviewapp.undo_stack
{
    internal class NSstackDL
    {
        private NSnodeBL top;

        public NSstackDL()
        {
            top = null;
        }

        public bool IsEmpty()
        {
            return top == null;
        }

        public void Push(FormDataBL item)
        {
            NSnodeBL newNode = new NSnodeBL(item);
            newNode.Next = top;
            top = newNode;
        }

        public FormDataBL Pop()
        {
            if (IsEmpty())
            {
                MessageBox.Show("Stack Underflow!");
                return null;
            }

            NSnodeBL temp = top;
            FormDataBL item = temp.Data;
            top = top.Next;
            return item;
        }
    }
}
