using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using reviewapp.reviews.BL;
using reviewapp.reviews.DL;

namespace reviewapp.undo_stack
{
    public static class NavigationStack
    {
        private static NSstackDL stack = new NSstackDL();

        public static void Push(Form form)
        {
            FormDataBL formData = new FormDataBL(form);
            stack.Push(formData);
        }

        public static Form Pop()
        {
            FormDataBL formData = stack.Pop();
            return formData?.FormInstance;
        }

        public static bool IsEmpty()
        {
            return stack.IsEmpty();
        }
    }
}
