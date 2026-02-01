using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using reviewapp.reviews.DL;
using reviewapp.undo_stack;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace reviewapp.reviews.UI
{
    public partial class BookReview : Form
    {
        public BookReview()
        {
            InitializeComponent();
        }
        public bookReviewBL input()
        {
            string title = textBox1.Text;
            string author = textBox2.Text;
            string genre = textBox3.Text;
            int rating = 0;
            if (radioButton4.Checked) rating = 1;
            if (radioButton3.Checked) rating = 2;
            if (radioButton6.Checked) rating = 3;
            if (radioButton5.Checked) rating = 4;
            if (radioButton7.Checked) rating = 5;
            string favQuote = richTextBox1.Text;
            string thoughts = richTextBox2.Text;
            return new bookReviewBL(title,author,genre,rating,thoughts,favQuote,SessionManager.Username);
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bookReviewBL book = input();
            bookQueueDL bookQueueDL = new bookQueueDL();
            bool flag = bookQueueDL.Enqueue(book);
            PostDeleteManager.RefreshAllUI();
            if (flag)
            {
                MessageBox.Show("Review Added.");
                button1.Visible= false;
                PostDeleteManager.RefreshAllUI();
            }
            else
            {
                MessageBox.Show("Try Again.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form previousFormData = NavigationStack.Pop();

            if (previousFormData != null)
            {
                this.Hide();
                PostDeleteManager.RefreshAllUI();
                previousFormData.Show();
            }
            else
            {
                MessageBox.Show("No previous page!");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
