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

namespace reviewapp.reviews.UI
{
    public partial class EditPost : Form
    {
        private bookReviewBL originalPost;
        private bookQueueDL postQueue = new bookQueueDL();
        public EditPost(bookReviewBL post)
        {
            InitializeComponent();
            originalPost = post;
            LoadPostData();
        }
        private void LoadPostData()
        {
            textBox1.Text = originalPost.Title;
            textBox2.Text = originalPost.Author;
            textBox3.Text = originalPost.Genre;
            richTextBox2.Text = originalPost.Thoughts;
            richTextBox1.Text = originalPost.FavouriteQuote;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text.Trim()))
            {
                MessageBox.Show("Please enter a title!");
                return;
            }

            if (string.IsNullOrEmpty(textBox2.Text.Trim()))
            {
                MessageBox.Show("Please enter an author!");
                return;
            }
            if (string.IsNullOrEmpty(textBox3.Text.Trim()))
            {
                MessageBox.Show("Please enter an genre!");
                return;
            }
            if (string.IsNullOrEmpty(richTextBox1.Text.Trim()))
            {
                MessageBox.Show("Please enter a Favourite Quote!");
                return;
            }
            if (string.IsNullOrEmpty(richTextBox2.Text.Trim()))
            {
                MessageBox.Show("Please enter you Review!");
                return;
            }
            int rating = 0;
            if (radioButton4.Checked) rating = 1;
            if (radioButton3.Checked) rating = 2;
            if (radioButton6.Checked) rating = 3;
            if (radioButton5.Checked) rating = 4;
            if (radioButton7.Checked) rating = 5;

            if (rating == 0)
            {
                MessageBox.Show("Please select a rating!");
                return;
            }
            if (postQueue.EditPost(
                originalPost.BookReviewID,
                textBox1.Text.Trim(),
                textBox2.Text.Trim(),
                textBox3.Text.Trim(),
                rating,
                richTextBox2.Text.Trim(),
                richTextBox1.Text.Trim()
            ))
            {
                MessageBox.Show("Post updated successfully!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to update post. Please try again.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
