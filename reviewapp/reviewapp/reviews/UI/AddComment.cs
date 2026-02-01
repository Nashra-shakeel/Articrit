using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using reviewapp.reviews.BL;
using reviewapp.reviews.DL;
using reviewapp.undo_stack;

namespace reviewapp.reviews.UI
{
    public partial class AddComment : Form
    {
        private int postid;
        public AddComment(int postID)
        {
            InitializeComponent();
            this.postid = postID;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form previousFormData = NavigationStack.Pop();

            if (previousFormData != null)
            {
                this.Hide();
                previousFormData.Show();
            }
            else
            {
                MessageBox.Show("No previous page!");
            }
        }
        public CommentBL input()
        {
            string text = richTextBox1.Text;
            return new CommentBL(postid, text, SessionManager.Username);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            CommentBL com = input();
            CommentQueueDL dl = new CommentQueueDL();
            bool flag = dl.Enqueue(com);
            if (flag)
            {
                MessageBox.Show("Comment Added.");
            }
            else
            {
                MessageBox.Show("Try Again.");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
