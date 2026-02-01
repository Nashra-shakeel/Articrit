using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using reviewapp.users.DL;
using reviewapp.reviews.DL;
using reviewapp.users.BL;
using reviewapp.undo_stack;

namespace reviewapp.reviews.UI
{
    public partial class Searching : Form
    {
        private userLL userList;
        private bookQueueDL postQueue;
        private bool isSearchingPosts = false;

        public Searching()
        {
            InitializeComponent();
            userList = new userLL();
            postQueue = new bookQueueDL();
            userList.LoadFromDatabase();
            bookDatabaseHelperDL.LoadQueueFromDatabase(postQueue);

            button4.Click += btnSearch_Click;
            textBox1.KeyPress += txtSearch_KeyPress;
            this.Load += Searching_Load;

            button1.Click += btnSearchPosts_Click;
            button2.Click += btnSearchFriends_Click;

            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            if (isSearchingPosts)
            {
                button1.Enabled = false;
                button1.BackColor = Color.Green;
                button1.ForeColor = Color.White;

                button2.Enabled = true;
                button2.BackColor = SystemColors.Control;
                button2.ForeColor = SystemColors.ControlText;

            }
            else
            {
                button1.Enabled = true;
                button1.BackColor = SystemColors.Control;
                button1.ForeColor = SystemColors.ControlText;

                button2.Enabled = false;
                button2.BackColor = Color.Green;
                button2.ForeColor = Color.White;

            }
        }

        private void btnSearchPosts_Click(object sender, EventArgs e)
        {
            isSearchingPosts = true;
            UpdateButtonStates();
            textBox1.Text = "";
            panel3.Controls.Clear();
        }

        private void btnSearchFriends_Click(object sender, EventArgs e)
        {
            isSearchingPosts = false;
            UpdateButtonStates();
            textBox1.Text = "";
            panel3.Controls.Clear();
        }

        private void Searching_Load(object sender, EventArgs e)
        {
            textBox1.Text = "";
            panel3.Controls.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Please enter a search keyword!");
                return;
            }

            if (isSearchingPosts)
            {
                SearchPosts(keyword);
            }
            else
            {
                SearchFriends(keyword);
            }
        }

        private void SearchPosts(string keyword)
        {
            List<bookReviewBL> results = postQueue.SearchPostsByKeyword(keyword);
            DisplayPostResults(results, keyword);
        }

        private void DisplayPostResults(List<bookReviewBL> posts, string keyword)
        {
            panel3.Controls.Clear();

            if (posts.Count == 0)
            {
                Label noResultsLabel = new Label();
                noResultsLabel.Text = $"No posts found containing '{keyword}'";
                noResultsLabel.AutoSize = true;
                noResultsLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                noResultsLabel.ForeColor = Color.White;
                noResultsLabel.Location = new Point(20, 20);
                panel3.Controls.Add(noResultsLabel);
                return;
            }

            int y = 10;

            foreach (bookReviewBL post in posts)
            {
                Panel postPanel = CreatePostResultPanel(post, panel3.Width, keyword);
                postPanel.Location = new Point(10, y);
                panel3.Controls.Add(postPanel);
                y += postPanel.Height + 15;
            }

            panel3.Refresh();
        }
        private void SearchFriends(string keyword)
        {
            userBL currentUser = userList.FindUserByUsername(SessionManager.Username);
            if (currentUser == null)
            {
                MessageBox.Show("Please log in first!");
                return;
            }
            List<string> mutualFriends = SearchMutualFriendsByKeyword(keyword, currentUser.UserId);
            DisplayMutualFriendResults(mutualFriends, keyword);
        }

        private List<string> SearchMutualFriendsByKeyword(string keyword, int currentUserId)
        {
            List<string> mutualFriends = new List<string>();

            friendLL friendsList = new friendLL();
            friendsList.LoadFromDatabase();

            List<string> allMutualFriends = friendsList.GetMutualFriendsUsernames(currentUserId);
            foreach (string username in allMutualFriends)
            {
                if (username.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    mutualFriends.Add(username);
                }
            }

            return mutualFriends;
        }

        private void DisplayMutualFriendResults(List<string> mutualFriends, string keyword)
        {
            panel3.Controls.Clear();

            if (mutualFriends.Count == 0)
            {
                Label noResultsLabel = new Label();
                noResultsLabel.Text = $"No mutual followers found containing '{keyword}'";
                noResultsLabel.AutoSize = true;
                noResultsLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                noResultsLabel.ForeColor = Color.White;
                noResultsLabel.Location = new Point(20, 20);
                panel3.Controls.Add(noResultsLabel);
                return;
            }

            int y = 10;

            foreach (string username in mutualFriends)
            {
                Label mutualLabel = new Label();
                mutualLabel.Text = $"🤝 {username}";
                mutualLabel.Location = new Point(10, y);
                mutualLabel.Size = new Size(panel3.Width - 30, 40);
                mutualLabel.AutoSize = false;
                mutualLabel.BackColor = Color.FromArgb(30, 0, 0);
                mutualLabel.ForeColor = Color.Gold;
                mutualLabel.Font = new Font("Microsoft Sans Serif", 11, FontStyle.Bold);
                mutualLabel.BorderStyle = BorderStyle.FixedSingle;
                mutualLabel.Padding = new Padding(5);
                mutualLabel.TextAlign = ContentAlignment.MiddleLeft;
                mutualLabel.Cursor = Cursors.Hand;

                panel3.Controls.Add(mutualLabel);
                y += 50;
            }

            panel3.Refresh();
        }

        private Panel CreatePostResultPanel(bookReviewBL post, int containerWidth, string keyword)
        {
            Panel panel = new Panel();
            panel.Width = containerWidth - 30;
            panel.Height = 180;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.BackColor = Color.FromArgb(60, 0, 0);
            panel.ForeColor = Color.White;
            panel.Padding = new Padding(10);
            panel.Tag = post;
            panel.Cursor = Cursors.Hand;

            // Username
            Label usernameLabel = new Label();
            usernameLabel.Text = post.username;
            usernameLabel.AutoSize = true;
            usernameLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            usernameLabel.ForeColor = Color.LightBlue;
            usernameLabel.BackColor = Color.Transparent;
            usernameLabel.Location = new Point(10, 10);
            panel.Controls.Add(usernameLabel);

            // Title
            Label titleLabel = new Label();
            titleLabel.Text = $"📖 {HighlightKeyword(post.Title, keyword)}";
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            titleLabel.ForeColor = Color.LightGreen;
            titleLabel.BackColor = Color.Transparent;
            titleLabel.Location = new Point(10, 35);
            panel.Controls.Add(titleLabel);

            // Author
            Label authorLabel = new Label();
            authorLabel.Text = $"✍️ {HighlightKeyword(post.Author, keyword)}";
            authorLabel.AutoSize = true;
            authorLabel.Font = new Font("Segoe UI", 9);
            authorLabel.ForeColor = Color.LightGray;
            authorLabel.BackColor = Color.Transparent;
            authorLabel.Location = new Point(10, 55);
            panel.Controls.Add(authorLabel);

            // Rating
            Label ratingLabel = new Label();
            ratingLabel.Text = $"⭐ {post.Rating}/5";
            ratingLabel.AutoSize = true;
            ratingLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            ratingLabel.ForeColor = Color.Gold;
            ratingLabel.BackColor = Color.Transparent;
            ratingLabel.Location = new Point(panel.Width - 80, 35);
            panel.Controls.Add(ratingLabel);

            // Review snippet
            string shortReview = post.Thoughts.Length > 100 ?
                post.Thoughts.Substring(0, 100) + "..." : post.Thoughts;

            Label reviewLabel = new Label();
            reviewLabel.Text = HighlightKeyword(shortReview, keyword);
            reviewLabel.MaximumSize = new Size(panel.Width - 40, 40);
            reviewLabel.AutoSize = true;
            reviewLabel.Font = new Font("Segoe UI", 9);
            reviewLabel.ForeColor = Color.White;
            reviewLabel.BackColor = Color.Transparent;
            reviewLabel.Location = new Point(10, 80);
            panel.Controls.Add(reviewLabel);

            // Stats Panel
            Panel statsPanel = new Panel();
            statsPanel.Width = panel.Width - 20;
            statsPanel.Height = 30;
            statsPanel.BackColor = Color.FromArgb(80, 0, 0);
            statsPanel.Location = new Point(10, 130);
            panel.Controls.Add(statsPanel);

            // Likes
            Label likesLabel = new Label();
            likesLabel.Text = $"♥ {post.likes} Likes";
            likesLabel.AutoSize = true;
            likesLabel.Font = new Font("Segoe UI", 9);
            likesLabel.ForeColor = Color.Tan;
            likesLabel.BackColor = Color.Transparent;
            likesLabel.Location = new Point(10, 5);
            statsPanel.Controls.Add(likesLabel);

            panel.Click += (s, e) =>
            {
                NavigateToForm(new CompletePost(post));
            };

            return panel;
        }

        private string HighlightKeyword(string text, string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return text;
            return text.Replace(keyword, $"{keyword}🔍");
        }

        private void FollowButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            userBL targetUser = (userBL)button.Tag;

            userDL currentUser = userBL.UserList.FindUserByUsername(SessionManager.Username) as userDL;
            if (currentUser?.FollowUser(targetUser.Username) == true)
            {
                button.Text = "Unfollow";
                button.BackColor = Color.OrangeRed;
                button.ForeColor = Color.White;
                button.Click -= FollowButton_Click;
                button.Click += UnfollowButton_Click;

                foreach (Control control in button.Parent.Controls)
                {
                    if (control is Label label && label.Text.Contains("Not Following"))
                    {
                        label.Text = "✅ Following";
                        label.ForeColor = Color.LightGreen;
                        break;
                    }
                }
            }
        }

        private void UnfollowButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            userBL targetUser = (userBL)button.Tag;
            button.Text = "Follow";
            button.BackColor = SystemColors.Control;
            button.ForeColor = SystemColors.ControlText;
            button.Click -= UnfollowButton_Click;
            button.Click += FollowButton_Click;

            // Update status label
            foreach (Control control in button.Parent.Controls)
            {
                if (control is Label label && label.Text.Contains("Following"))
                {
                    label.Text = "🔍 Not Following";
                    label.ForeColor = Color.Gray;
                    break;
                }
            }
        }
        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.Handled = true;
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void button4_Click(object sender, EventArgs e)
        {
        }
        private void NavigateToForm(Form newForm)
        {
            NavigationStack.Push(this);
            this.Hide();
            newForm.Show();
        }
        private void profileButton_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Profile());
        }

        private void PostButton_Click_1(object sender, EventArgs e)
        {
            NavigateToForm(new Feed1());
        }

        private void searchButton_Click_1(object sender, EventArgs e)
        {
            NavigateToForm(new Searching());
        }

        private void addPostButton_Click_1(object sender, EventArgs e)
        {
            NavigateToForm(new BookReview());
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            NavigateToForm(new BookReview());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Profile());
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        public void RefreshResults()
        {
            string currentKeyword = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(currentKeyword))
            {
                panel3.Controls.Clear();
                return;
            }
            if (isSearchingPosts)
            {
                SearchPosts(currentKeyword);
            }
            else
            {
                SearchFriends(currentKeyword);
            }
        }

        private void button5_Click(object sender, EventArgs e)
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}