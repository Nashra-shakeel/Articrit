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
using reviewapp.users.BL;
using reviewapp.users.DL;

namespace reviewapp.reviews.UI
{
    public partial class Feed1 : Form
    {
        private bookQueueDL postQueue = new bookQueueDL();
        private Panel mainScrollPanel;
        private userLL userList = new userLL();

        public Feed1()
        {
            InitializeComponent();
            userList.LoadFromDatabase();
            CreateMainScrollPanel();
            LoadPostsFromDatabase();
            LoadPostsToDynamicPanels();
            LikeManager.Initialize(postQueue);
        }

        private void CreateMainScrollPanel()
        {
            if (mainScrollPanel != null)
            {
                this.Controls.Remove(mainScrollPanel);
                mainScrollPanel.Dispose();
            }

            mainScrollPanel = new Panel();
            mainScrollPanel.Name = "mainScrollPanel";
            mainScrollPanel.AutoScroll = true;
            mainScrollPanel.BackColor = Color.FromArgb(30, 0, 0);
            mainScrollPanel.BorderStyle = BorderStyle.FixedSingle;
            int startX = sidePanel.Right + 10;
            mainScrollPanel.Location = new Point(startX, 10);
            mainScrollPanel.Size = new Size(this.ClientSize.Width - 40, this.ClientSize.Height - mainScrollPanel.Top - 20);

            this.Controls.Add(mainScrollPanel);
            mainScrollPanel.BringToFront();
        }

        private void LoadPostsFromDatabase()
        {
            bookDatabaseHelperDL.LoadQueueFromDatabase(postQueue);
        }

        private void LoadPostsToDynamicPanels()
        {
            if (mainScrollPanel == null) return;

            mainScrollPanel.Controls.Clear();
            mainScrollPanel.BackColor = Color.FromArgb(30, 0, 0);

            List<bookReviewBL> allPosts = postQueue.GetAllPosts();

            MessageBox.Show($"Found {allPosts.Count} posts in queue");

            if (allPosts.Count == 0)
            {
                Label noPostsLabel = new Label();
                noPostsLabel.Text = "No posts found. Be the first to create a review!";
                noPostsLabel.AutoSize = true;
                noPostsLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                noPostsLabel.ForeColor = Color.White;
                noPostsLabel.Location = new Point(20, 20);
                mainScrollPanel.Controls.Add(noPostsLabel);
                return;
            }

            int y = 10;

            foreach (bookReviewBL post in allPosts)
            {
                Panel postPanel = CreatePostPanel(post, mainScrollPanel.Width);
                postPanel.Location = new Point(10, y);
                mainScrollPanel.Controls.Add(postPanel);

                y += postPanel.Height + 15;
            }

            mainScrollPanel.Refresh();
        }

        private Panel CreatePostPanel(bookReviewBL post, int containerWidth)
        {
            Panel panel = new Panel();
            panel.Width = containerWidth - 30;
            panel.Height = 200; 
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.BackColor = Color.FromArgb(60, 0, 0);
            panel.ForeColor = Color.White;
            panel.Padding = new Padding(10);
            panel.Tag = post;
            panel.Cursor = Cursors.Hand;

            Label usernameLabel = new Label();
            usernameLabel.Text = post.username;
            usernameLabel.AutoSize = true;
            usernameLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            usernameLabel.ForeColor = Color.LightBlue;
            usernameLabel.BackColor = Color.Transparent;
            usernameLabel.Location = new Point(10, 10);
            panel.Controls.Add(usernameLabel);

            if (post.username != SessionManager.Username)
            {
                Button followButton = new Button();
                followButton.Size = new Size(80, 25);
                followButton.Location = new Point(panel.Width - 90, 10);
                followButton.FlatStyle = FlatStyle.Flat;
                followButton.Tag = post;
                followButton.Click += FollowButton_Click;

                userBL currentUser = userList.FindUserByUsername(SessionManager.Username);
                userBL postUser = userList.FindUserByUsername(post.username);

                if (currentUser != null && postUser != null && IsFollowing(currentUser.UserId, postUser.UserId))
                {
                    followButton.Text = "Following";
                    followButton.BackColor = Color.Green;
                    followButton.ForeColor = Color.White;
                    followButton.Enabled = false;
                }
                else
                {
                    followButton.Text = "Follow";
                    followButton.BackColor = SystemColors.Control;
                    followButton.ForeColor = SystemColors.ControlText;
                    followButton.Enabled = true;
                }

                panel.Controls.Add(followButton);
            }

            Label titleLabel = new Label();
            titleLabel.Text = $"📖 {post.Title}";
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            titleLabel.ForeColor = Color.LightGreen;
            titleLabel.BackColor = Color.Transparent;
            titleLabel.Location = new Point(10, 40);
            panel.Controls.Add(titleLabel);

            Label authorLabel = new Label();
            authorLabel.Text = $"✍️ {post.Author}";
            authorLabel.AutoSize = true;
            authorLabel.Font = new Font("Segoe UI", 9);
            authorLabel.ForeColor = Color.LightGray;
            authorLabel.BackColor = Color.Transparent;
            authorLabel.Location = new Point(10, 60);
            panel.Controls.Add(authorLabel);

            Label ratingLabel = new Label();
            ratingLabel.Text = $"⭐ {post.Rating}/5";
            ratingLabel.AutoSize = true;
            ratingLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            ratingLabel.ForeColor = Color.Gold;
            ratingLabel.BackColor = Color.Transparent;
            ratingLabel.Location = new Point(panel.Width - 80, 40);
            panel.Controls.Add(ratingLabel);

            Label reviewLabel = new Label();
            reviewLabel.Text = post.Thoughts;
            reviewLabel.MaximumSize = new Size(panel.Width - 40, 60);
            reviewLabel.AutoSize = true;
            reviewLabel.Font = new Font("Segoe UI", 9);
            reviewLabel.ForeColor = Color.White;
            reviewLabel.BackColor = Color.Transparent;
            reviewLabel.Location = new Point(10, 85);
            reviewLabel.Cursor = Cursors.Hand;
            reviewLabel.Click += ReviewLabel_Click;
            panel.Controls.Add(reviewLabel);

            Panel statsPanel = new Panel();
            statsPanel.Width = panel.Width - 20;
            statsPanel.Height = 30;
            statsPanel.BackColor = Color.FromArgb(80, 0, 0);
            statsPanel.Location = new Point(10, 150);
            panel.Controls.Add(statsPanel);

            Label likeLabel = new Label();
            likeLabel.Text = $"♥ {post.likes}";
            likeLabel.AutoSize = true;
            likeLabel.Font = new Font("Segoe UI", 9);
            likeLabel.ForeColor = Color.Tan; 
            likeLabel.BackColor = Color.Transparent;
            likeLabel.Location = new Point(10, 5);
            likeLabel.Cursor = Cursors.Hand;
            likeLabel.Tag = post;
            likeLabel.Click += LikeLabel_Click;
            statsPanel.Controls.Add(likeLabel);

            Label commentLabel = new Label();
            commentLabel.Text = "💬 Comment";
            commentLabel.AutoSize = true;
            commentLabel.Font = new Font("Segoe UI", 9);
            commentLabel.ForeColor = Color.LightBlue;
            commentLabel.BackColor = Color.Transparent;
            commentLabel.Location = new Point(statsPanel.Width - 100, 5);
            commentLabel.Cursor = Cursors.Hand;
            commentLabel.Tag = post;
            commentLabel.Click += CommentLabel_Click;
            statsPanel.Controls.Add(commentLabel);

            panel.Click += Panel_Click;
            usernameLabel.Click += Panel_Click;
            titleLabel.Click += Panel_Click;
            authorLabel.Click += Panel_Click;
            ratingLabel.Click += Panel_Click;
            reviewLabel.Click += ReviewLabel_Click;
            statsPanel.Click += Panel_Click;

            return panel;
        }
        private void LikeLabel_Click(object sender, EventArgs e)
        {
            Label clickedLabel = (Label)sender;
            bookReviewBL currentPost = (bookReviewBL)clickedLabel.Tag;
            bool wasLiked = (clickedLabel.ForeColor == Color.Tan);
            int previousLikeCount = currentPost.likes;
            int newLikeCount;
            if (clickedLabel.ForeColor == Color.Tan)
            {
                newLikeCount = currentPost.likes + 1;
            }
            else
            {
                newLikeCount = currentPost.likes - 1;
                if (newLikeCount < 0) newLikeCount = 0;
            }
            bool success = postQueue.UpdatePostLikes(currentPost.Title, currentPost.username, newLikeCount);

            if (success)
            {
                if (clickedLabel.ForeColor == Color.Tan)
                {
                    clickedLabel.ForeColor = Color.Maroon;
                    clickedLabel.Text = "♥ Liked";
                }
                else
                {
                    clickedLabel.ForeColor = Color.Tan;
                    clickedLabel.Text = "♥ Like";
                }

                currentPost.likes = newLikeCount;
                clickedLabel.Text = $"♥ {newLikeCount}";
                LikeManager.PushLikeAction(currentPost, wasLiked, previousLikeCount);
            }
        }
        private void CommentLabel_Click(object sender, EventArgs e)
        {
            Label clickedLabel = (Label)sender;
            bookReviewBL currentPost = (bookReviewBL)clickedLabel.Tag;
            int postID = currentPost.BookReviewID;
            NavigateToForm(new AddComment(postID));

        }

        private bool IsFollowing(int followerId, int followingId)
        {
            string query = $"SELECT COUNT(*) FROM friends WHERE userID1 = {followerId} AND userID2 = {followingId}";
            var reader = DatabaseHelper.Instance.getData(query);

            if (reader.Read())
            {
                int count = reader.GetInt32(0);
                reader.Close();
                return count > 0;
            }
            reader.Close();
            return false;
        }

        private void FollowButton_Click(object sender, EventArgs e)
        {
            Button followButton = (Button)sender;
            bookReviewBL post = followButton.Tag as bookReviewBL;
            friendLL friendLL=new friendLL();

            if (post == null) return;

            userDL currentUser = userBL.UserList.FindUserByUsername(SessionManager.Username) as userDL;
            userBL postUser = userBL.UserList.FindUserByUsername(post.username);

            if (currentUser == null || postUser == null) return;
            if (currentUser.FollowUser(post.username))
            {
                MessageBox.Show($"You are now following {postUser.Username}!");
                followButton.Text = "Following";
                followButton.BackColor = Color.Green;
                followButton.ForeColor = Color.White;
                followButton.Enabled = false;
                userList.LoadFromDatabase();
            }
        }
        private void Panel_Click(object sender, EventArgs e)
        {
            Control clickedControl = (Control)sender;
            Panel postPanel = clickedControl as Panel ?? (Panel)clickedControl.Parent;
            bookReviewBL post = (bookReviewBL)postPanel.Tag;
            NavigateToForm(new CompletePost(post));
        }
        private void ReviewLabel_Click(object sender, EventArgs e)
        {
            Label clickedLabel = (Label)sender;
            Panel parentPanel = (Panel)clickedLabel.Parent;
            bookReviewBL post = (bookReviewBL)parentPanel.Tag;
            NavigateToForm(new CompletePost(post));
        }

        public void RefreshPosts()
        {
            LoadPostsFromDatabase();
            LoadPostsToDynamicPanels();
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void feedPanel_Paint(object sender, PaintEventArgs e) { }
        private void label12_Click(object sender, EventArgs e) { }
        private void label5_Click_1(object sender, EventArgs e) { }
        private void label20_Click(object sender, EventArgs e) { }
        private void label23_Click(object sender, EventArgs e) { }
        private void label30_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }

        private void button1_Click_1(object sender, EventArgs e)
        {
            LoadPostsFromDatabase();

            List<bookReviewBL> allPosts = postQueue.GetAllPostsReverse();

            LoadPostsToDynamicPanelsReverse(allPosts);

            MessageBox.Show("Feed sorted: Newest to Oldest");
        }
        private void LoadPostsToDynamicPanelsReverse(List<bookReviewBL> allPosts)
        {
            if (mainScrollPanel == null) return;

            mainScrollPanel.Controls.Clear();
            mainScrollPanel.BackColor = Color.FromArgb(30, 0, 0);

            MessageBox.Show($"Found {allPosts.Count} posts in queue (Newest first)");

            if (allPosts.Count == 0)
            {
                Label noPostsLabel = new Label();
                noPostsLabel.Text = "No posts found. Be the first to create a review!";
                noPostsLabel.AutoSize = true;
                noPostsLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                noPostsLabel.ForeColor = Color.White;
                noPostsLabel.Location = new Point(20, 20);
                mainScrollPanel.Controls.Add(noPostsLabel);
                return;
            }

            int y = 10;

            foreach (bookReviewBL post in allPosts)
            {
                Panel postPanel = CreatePostPanel(post, mainScrollPanel.Width);
                postPanel.Location = new Point(10, y);
                mainScrollPanel.Controls.Add(postPanel);

                y += postPanel.Height + 15;
            }

            mainScrollPanel.Refresh();
        }
        private void NavigateToForm(Form newForm)
        {
            NavigationStack.Push(this);
            this.Hide();
            newForm.Show();
        }
        private void profileButton_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile();
            profile.RefreshProfileData();
            NavigateToForm(new Profile());

        }

        private void PostButton_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Feed1());
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Searching());
        }

        private void addPostButton_Click(object sender, EventArgs e)
        {
            NavigateToForm(new BookReview());
        }

        private void button7_Click(object sender, EventArgs e)
        {
           NavigateToForm(new trendingPosts());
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
    }
}