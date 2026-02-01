using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using reviewapp.reviews.DL;

namespace reviewapp
{
    internal class bookLL
    {
        private bookNodeBL head;
        public bookLL()
        {
            head = null;
        }
        public bookNodeBL GetHead()
        {
            return head;
        }
        public void SetHead(bookNodeBL newHead)
        {
            head = newHead;
        }
        public bool IsEmpty()
        {
            return head == null;
        }
        public void ClearList()
        {
            head = null;
        }

        public bookNodeBL InsertAtEnd(bookReviewBL x)
        {
            bookNodeBL newNode = new bookNodeBL(x);

            if (head == null)
            {
                head = newNode;
                return head;
            }

            bookNodeBL temp = head;

            while (temp.next != null)
            {
                temp = temp.next;
            }

            temp.next = newNode;
            return head;
        }



        public bool DeleteFromStart()
        {
            if (head == null)
                return false;

            head = head.next;
            return true;
        }
        public void DisplayList()
        {
            bookNodeBL temp = head;
            Console.WriteLine("Books in List:");

            while (temp != null)
            {
                Console.WriteLine("\nTitle: " + temp.data.Title +
                                  "\nAuthor: " + temp.data.Author +
                                  "\nGenre: " + temp.data.Genre +
                                  "\nRating: " + temp.data.Rating +
                                  "\nReview: " + temp.data.Thoughts);

                temp = temp.next;
            }
        }
        public List<bookReviewBL> GetAllItems()
        {
            List<bookReviewBL> items = new List<bookReviewBL>();
            bookNodeBL temp = head;

            while (temp != null)
            {
                items.Add(temp.data);
                temp = temp.next;
            }

            return items;
        }
        public bookReviewBL GetHeadData()
        {
            if (head == null)
                return null;

            return head.data;
        }
        public List<bookReviewBL> GetAllItemsReverse()
        {
            List<bookReviewBL> items = new List<bookReviewBL>();
            StackDL stack = new StackDL();
            bookNodeBL temp = head;
            while (temp != null)
            {
                stack.Push(temp.data);
                temp = temp.next;
            }
            while (!stack.IsEmpty())
            {
                bookReviewBL item = stack.Pop();
                if (item != null)
                {
                    items.Add(item);
                }
            }

            return items;
        }
    }
}
