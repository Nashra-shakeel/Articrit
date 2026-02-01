using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using reviewapp.undo_stack;

namespace reviewapp.reviews.UI
{
    public partial class CompletePost : Form
    {
        private bookReviewBL post;
        public CompletePost(bookReviewBL post)
        {
            InitializeComponent();
            this.post = post;
            LoadCompletePost();
            
            panel3.Visible=false;
        }
        private void LoadCompletePost()
        {
            // Set all the detailed information
            titlelabel.Text = post.Title;
            autherlabel.Text = $"{post.Author}";
            genrelabel.Text = $"{post.Genre}";
            ratinglabel.Text = $"{post.Rating}/5 ⭐";
            usernamelabel.Text = $"Posted by: {post.username}";

            reviewtxt.Text = post.Thoughts;
            reviewtxt.ReadOnly = true;
            reviewtxt.ScrollBars = RichTextBoxScrollBars.Vertical; ;

            favquotetxt.Text = $"\"{post.FavouriteQuote}\"";
            favquotetxt.ReadOnly = true;

            likecount.Text = $"{post.likes} Likes";
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void commentLabel1_Click(object sender, EventArgs e)
        {
            panel3.Visible = !panel3.Visible;

            Label commentLabel = (Label)sender;

            if (panel3.Visible)
            {
                LoadCommentsToScrollablePanel();
                commentLabel.Text = "💬 Hide Comments";
            }
            else
            {
                commentLabel.Text = "💬 Show Comments";
            }
        }
        private void LoadCommentsToScrollablePanel()
        {
            panel3.Controls.Clear();

            string query = $"SELECT username, comment FROM comments WHERE postID = {post.BookReviewID}";
            var reader = DatabaseHelper.Instance.getData(query);

            int yPosition = 10;

            for (int i = 0; i < 6 && reader.Read(); i++)
            {
                string username = reader.GetString(0);
                string comment = reader.GetString(1);

                Label commentLabel = new Label();
                commentLabel.Name = $"commentLabel{i + 1}";
                commentLabel.Text = $"{username}: {comment}";
                commentLabel.Location = new Point(10, yPosition);
                commentLabel.Size = new Size(panel3.Width - 30, 40);
                commentLabel.AutoSize = false;
                commentLabel.BackColor = Color.FromArgb(30, 0, 0);
                commentLabel.ForeColor = Color.Tan;
                commentLabel.Font = new Font("Microsoft Sans Serif", 11);
                commentLabel.BorderStyle = BorderStyle.FixedSingle;
                commentLabel.Padding = new Padding(5);

                panel3.Controls.Add(commentLabel);

                yPosition += 50;
            }
            reader.Close();
        }

        private void likecount_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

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

        private void ratinglabel_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
