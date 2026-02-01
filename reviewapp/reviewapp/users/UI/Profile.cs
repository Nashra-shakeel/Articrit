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
using reviewapp.reviews.UI;
using reviewapp.undo_stack;
using reviewapp.users.BL;
using reviewapp.users.DL;

namespace reviewapp
{
    public partial class Profile : Form
    {
        private bookQueueDL postQueue = new bookQueueDL();
        public Profile()
        {
            InitializeComponent();
            bookDatabaseHelperDL.LoadQueueFromDatabase(postQueue);
            int count = postQueue.CountUserReviews(SessionManager.Username);
            postNo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            postNo.ForeColor = Color.Tan;
            postNo.Text = count.ToString();

            userLL userList = new userLL();
            userList.LoadFromDatabase();

            int followersCount = userList.CountUserFollowers(SessionManager.Username);
            followersNo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            followersNo.ForeColor = Color.Tan;
            followersNo.Text = followersCount.ToString();

            int followingCount = userList.CountUserFollowing(SessionManager.Username);
            followingNo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            followingNo.ForeColor = Color.Tan;
            followingNo.Text = followingCount.ToString();
            panel3.Visible = false;

            followersNo.MouseDown += followersNo_MouseDown;
            followingNo.MouseDown += followingNo_MouseDown;

            followersNo.Cursor = Cursors.Hand;
            followingNo.Cursor = Cursors.Hand;

            panel3.BackColor = Color.FromArgb(40, 0, 0);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.AutoScroll = true;

            panel3.BackColor = Color.FromArgb(40, 0, 0);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.AutoScroll = true;
            PostDeleteManager.Initialize(postQueue);
        }

        private void Profile_Load(object sender, EventArgs e)
        {
            BioPanel.Hide();
            Biobutton2.Hide();
            BiorichTextBox1.Hide();
            LoadUserBio();
            CreateMainScrollPanel();

            try
            {
                LoadUserBookReviews(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading profile: {ex.Message}");
            }
        }
        private void LoadUserBio()
        {
            try
            {

                userDL user = new userDL("");
                string bio = user.GetBio();


                if (!string.IsNullOrEmpty(bio))
                {
                    BioLabel.Show();
                    BioLabel.ForeColor = Color.Tan;
                    BioLabel.Text = bio;
                    button1.Hide();
                }
                else
                {
                    BioLabel.Hide();
                    button1.Show(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading bio: {ex.Message}");
            }
        }

        private void CreateMainScrollPanel()
        {
            Panel existingPanel = this.Controls.Find("mainScrollPanel", true).FirstOrDefault() as Panel;
            if (existingPanel != null)
            {
                this.Controls.Remove(existingPanel);
                existingPanel.Dispose();
            }
            Panel mainScrollPanel = new Panel();
            mainScrollPanel.Name = "mainScrollPanel";
            mainScrollPanel.AutoScroll = true;
            mainScrollPanel.BackColor = Color.FromArgb(30, 0, 0);
            mainScrollPanel.BorderStyle = BorderStyle.FixedSingle;
            int startX = sidePanel.Right + 10;
            mainScrollPanel.Location = new Point(startX, EditProfileButton.Bottom + 30);
            int availableWidth = this.ClientSize.Width - startX - 20;
            mainScrollPanel.Size = new Size(availableWidth, this.ClientSize.Height - mainScrollPanel.Top - 20);

            this.Controls.Add(mainScrollPanel);
            mainScrollPanel.BringToFront();
        }
        public void LoadUserBookReviews(bool refreshFromDatabase = false)
        {
            Panel mainScrollPanel = this.Controls.Find("mainScrollPanel", true).FirstOrDefault() as Panel;

            if (mainScrollPanel == null)
            {
                MessageBox.Show("mainScrollPanel not found! Please check the control name.");
                return;
            }

            mainScrollPanel.Controls.Clear();
            mainScrollPanel.BackColor = Color.FromArgb(30, 0, 0);
            mainScrollPanel.BringToFront();
            if (refreshFromDatabase)
            {
                bookDatabaseHelperDL.LoadQueueFromDatabase(postQueue);
            }

            var allPosts = postQueue.GetAllPosts();
            List<bookReviewBL> userBookReviews = allPosts
                .Where(review => review.username == SessionManager.Username)
                .ToList();

            if (userBookReviews.Count == 0)
            {
                Label noPostsLabel = new Label();
                noPostsLabel.Text = "No book reviews found. Create your first review!";
                noPostsLabel.AutoSize = true;
                noPostsLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                noPostsLabel.ForeColor = Color.White;
                noPostsLabel.Location = new Point(20, 20);
                mainScrollPanel.Controls.Add(noPostsLabel);
                return;
            }

            int y = 10;

            foreach (bookReviewBL bookReview in userBookReviews)
            {
                Panel bookPanel = CreateBookReviewPanel(bookReview, mainScrollPanel.Width);
                bookPanel.Location = new Point(10, y);
                bookPanel.BackColor = Color.FromArgb(60, 0, 0);
                bookPanel.BorderStyle = BorderStyle.FixedSingle;

                mainScrollPanel.Controls.Add(bookPanel);
                y += bookPanel.Height + 15;
            }

            mainScrollPanel.Refresh();
            this.Refresh();
        }

        private Panel CreateBookReviewPanel(bookReviewBL bookReview, int containerWidth)
        {
            Panel panel = new Panel();
            panel.Width = containerWidth - 30;
            panel.Height = 200;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.BackColor = Color.FromArgb(60, 0, 0);
            panel.ForeColor = Color.White; 
            panel.Padding = new Padding(10);
            panel.Tag = bookReview;
            panel.Cursor = Cursors.Hand;

            panel.Visible = true;
            panel.Enabled = true;

            // Title Label 
            Label titleLabel = new Label();
            titleLabel.Text = $"📖 {bookReview.Title}";
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            titleLabel.ForeColor = Color.LightGreen;
            titleLabel.BackColor = Color.Transparent;
            titleLabel.Location = new Point(10, 10);
            titleLabel.Cursor = Cursors.Hand;
            panel.Controls.Add(titleLabel);

            // Author Label
            Label authorLabel = new Label();
            authorLabel.Text = $"✍️ {bookReview.Author}";
            authorLabel.AutoSize = true;
            authorLabel.Font = new Font("Segoe UI", 10);
            authorLabel.ForeColor = Color.LightBlue;
            authorLabel.BackColor = Color.Transparent;
            authorLabel.Location = new Point(10, 35);
            authorLabel.Cursor = Cursors.Hand;
            panel.Controls.Add(authorLabel);

            // Genre Label
            Label genreLabel = new Label();
            genreLabel.Text = $"🎭 {bookReview.Genre}";
            genreLabel.AutoSize = true;
            genreLabel.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            genreLabel.ForeColor = Color.LightGray;
            genreLabel.BackColor = Color.Transparent;
            genreLabel.Location = new Point(10, 60);
            genreLabel.Cursor = Cursors.Hand;
            panel.Controls.Add(genreLabel);

            // Rating Label
            Label ratingLabel = new Label();
            ratingLabel.Text = $"⭐ {bookReview.Rating}/5";
            ratingLabel.AutoSize = true;
            ratingLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            ratingLabel.ForeColor = Color.Gold;
            ratingLabel.BackColor = Color.Transparent;
            ratingLabel.Location = new Point(panel.Width - 80, 10);
            ratingLabel.Cursor = Cursors.Hand;
            panel.Controls.Add(ratingLabel);

            // Review Text
            Label reviewLabel = new Label();
            string shortReview = bookReview.Thoughts?.Length > 100
                ? bookReview.Thoughts.Substring(0, 100) + "..."
                : bookReview.Thoughts ?? "No review text available";
            reviewLabel.Text = shortReview;
            reviewLabel.MaximumSize = new Size(panel.Width - 40, 40);
            reviewLabel.AutoSize = true;
            reviewLabel.Font = new Font("Segoe UI", 9);
            reviewLabel.ForeColor = Color.White;
            reviewLabel.BackColor = Color.Transparent;
            reviewLabel.Location = new Point(10, 85);
            reviewLabel.Cursor = Cursors.Hand;
            panel.Controls.Add(reviewLabel);

            // Stats Panel
            Panel statsPanel = new Panel();
            statsPanel.Width = panel.Width - 20;
            statsPanel.Height = 25;
            statsPanel.BackColor = Color.FromArgb(80, 0, 0);
            statsPanel.Location = new Point(10, 130);
            statsPanel.Cursor = Cursors.Hand;
            panel.Controls.Add(statsPanel);

            // Likes Count
            Label likesLabel = new Label();
            likesLabel.Text = $"❤️ {bookReview.likes} Likes";
            likesLabel.AutoSize = true;
            likesLabel.Font = new Font("Segoe UI", 9);
            likesLabel.ForeColor = Color.LightCoral;
            likesLabel.BackColor = Color.Transparent;
            likesLabel.Location = new Point(15, 5);
            likesLabel.Cursor = Cursors.Hand;
            statsPanel.Controls.Add(likesLabel);

            // Comments Count
            Label commentsLabel = new Label();
            commentsLabel.Text = $"💬 {GetCommentCount(bookReview.BookReviewID)} Comments";
            commentsLabel.AutoSize = true;
            commentsLabel.Font = new Font("Segoe UI", 9);
            commentsLabel.ForeColor = Color.LightBlue;
            commentsLabel.BackColor = Color.Transparent;
            commentsLabel.Location = new Point(statsPanel.Width - 130, 5);
            commentsLabel.Cursor = Cursors.Hand;
            statsPanel.Controls.Add(commentsLabel);

            // Edit Button
            Button editButton = new Button();
            editButton.Text = "✏️ Edit";
            editButton.Size = new Size(70, 25);
            editButton.Location = new Point(10, 160);
            editButton.BackColor = Color.SteelBlue;
            editButton.ForeColor = Color.White;
            editButton.FlatStyle = FlatStyle.Flat;
            editButton.Tag = bookReview; // Store the post in button tag
            editButton.Click += EditButton_Click;
            panel.Controls.Add(editButton);

            // Delete Button
            Button deleteButton = new Button();
            deleteButton.Text = "🗑️ Delete";
            deleteButton.Size = new Size(70, 25);
            deleteButton.Location = new Point(90, 160);
            deleteButton.BackColor = Color.Crimson;
            deleteButton.ForeColor = Color.White;
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.Tag = bookReview; // Store the post in button tag
            deleteButton.Click += DeleteButton_Click;
            panel.Controls.Add(deleteButton);

            panel.Click += (s, e) => ShowCompletePost(bookReview);
            titleLabel.Click += (s, e) => ShowCompletePost(bookReview);
            authorLabel.Click += (s, e) => ShowCompletePost(bookReview);
            genreLabel.Click += (s, e) => ShowCompletePost(bookReview);
            ratingLabel.Click += (s, e) => ShowCompletePost(bookReview);
            reviewLabel.Click += (s, e) => ShowCompletePost(bookReview);
            statsPanel.Click += (s, e) => ShowCompletePost(bookReview);
            likesLabel.Click += (s, e) => ShowCompletePost(bookReview);
            commentsLabel.Click += (s, e) => ShowCompletePost(bookReview);

            return panel;
        }
        private void EditButton_Click(object sender, EventArgs e)
        {
            Button editButton = (Button)sender;
            bookReviewBL post = editButton.Tag as bookReviewBL;

            if (post != null)
            {
                EditPost editForm = new EditPost(post);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUserBookReviews(true);
                }
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            Button deleteButton = (Button)sender;
            bookReviewBL post = deleteButton.Tag as bookReviewBL;

            if (post != null)
            {
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete your review for '{post.Title}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    if (PostDeleteManager.DeletePost(post))
                    {
                        MessageBox.Show("Post deleted successfully! Use Undo to restore before closing the program.");
                        LoadUserBookReviews();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete post. Please try again.");
                    }
                }
            }
        }
        private void ShowCompletePost(bookReviewBL bookReview)
        {
            NavigateToForm(new CompletePost(bookReview));
        }

        private int GetCommentCount(int bookReviewId)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM comments WHERE postID = {bookReviewId}";
                var reader = DatabaseHelper.Instance.getData(query);

                if (reader.Read())
                {
                    int count = reader.GetInt32(0);
                    reader.Close();
                    return count;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            return 0;
        }
        private void panel1_Paint(object sender, EventArgs e)
        {

        }
        private void postNo_Click(object sender, EventArgs e)
        {
           
        }

        private void Bio_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            BioPanel.Show();
            Biobutton2.Show();
            BiorichTextBox1.Show();
        }

        private void Biobutton2_Click(object sender, EventArgs e)
        {
            string bio = BiorichTextBox1.Text;
            userDL user=new userDL(bio);
            user.AddBio();
            BioPanel.Hide();
            Biobutton2.Hide();
            BiorichTextBox1.Hide();
            button1.Hide();
            BioLabel.Show();
            bio = user.GetBio();
            BioLabel.ForeColor = Color.Tan;
            BioLabel.Text= bio;
        }



        private void BioPanel_Paint(object sender, PaintEventArgs e)
        {

        }
        private void followersNo_MouseDown(object sender, MouseEventArgs e)
        {
            ToggleFollowersPanel();
        }

        private void followingNo_MouseDown(object sender, MouseEventArgs e)
        {
            ToggleFollowingPanel();
        }

        private void ToggleFollowersPanel()
        {
            panel3.Visible = true;
            LoadFollowersToScrollablePanel();
            panel3.BringToFront();
        }

        private void ToggleFollowingPanel()
        {
            panel3.Visible = true;
            LoadFollowingToScrollablePanel();
            panel3.BringToFront();
        }
        private void followersNo_Click(object sender, EventArgs e)
        {
            panel3.Visible = !panel3.Visible;

            if (panel3.Visible)
            {
                LoadFollowersToScrollablePanel();
                panel3.BringToFront();
                panel3.Focus();
            }
        }

        private void followingNo_Click(object sender, EventArgs e)
        {
            panel3.Visible = !panel3.Visible;

            if (panel3.Visible)
            {
                LoadFollowingToScrollablePanel();
                panel3.BringToFront();
                panel3.Focus();
            }
        }
        private void LoadFollowersToScrollablePanel()
        {
            panel3.Controls.Clear();

            friendLL friendsList = new friendLL();
            friendsList.LoadFromDatabase();

            List<string> followers = friendsList.GetFollowerUsernames(SessionManager.userid()); // You need to define currentUserId

            int yPosition = 10;

            for (int i = 0; i < Math.Min(6, followers.Count); i++)
            {
                string username = followers[i];

                Label followerLabel = new Label();
                followerLabel.Name = $"followerLabel{i + 1}";
                followerLabel.Text = username;
                followerLabel.Location = new Point(10, yPosition);
                followerLabel.Size = new Size(panel3.Width - 30, 40);
                followerLabel.AutoSize = false;
                followerLabel.BackColor = Color.FromArgb(30, 0, 0);
                followerLabel.ForeColor = Color.LightBlue; // Different color for followers
                followerLabel.Font = new Font("Microsoft Sans Serif", 11, FontStyle.Bold);
                followerLabel.BorderStyle = BorderStyle.FixedSingle;
                followerLabel.Padding = new Padding(5);
                followerLabel.TextAlign = ContentAlignment.MiddleLeft;
                followerLabel.Cursor = Cursors.Hand;

                panel3.Controls.Add(followerLabel);

                yPosition += 50;
            }
            if (followers.Count == 0)
            {
                Label noFollowersLabel = new Label();
                noFollowersLabel.Text = "No followers yet";
                noFollowersLabel.Location = new Point(10, yPosition);
                noFollowersLabel.Size = new Size(panel3.Width - 30, 40);
                noFollowersLabel.ForeColor = Color.Gray;
                noFollowersLabel.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Italic);
                noFollowersLabel.TextAlign = ContentAlignment.MiddleCenter;
                    panel3.Controls.Add(noFollowersLabel);
            }
        }

        private void LoadFollowingToScrollablePanel()
        {
            panel3.AutoScroll = true;
            panel3.Visible = true;

            panel3.SuspendLayout();
            panel3.Controls.Clear();

            friendLL friendsList = new friendLL();
            friendsList.LoadFromDatabase();

            List<string> following = friendsList.GetFollowingUsernames(SessionManager.userid());


            int yPosition = 10;

            for (int i = 0; i < following.Count; i++)
            {
                string username = following[i];

                Label followingLabel = new Label();
                followingLabel.Name = $"followingLabel{i + 1}";
                followingLabel.Text = username;
                followingLabel.Location = new Point(10, yPosition);
                followingLabel.Size = new Size(panel3.Width - 30, 40);
                followingLabel.AutoSize = false;
                followingLabel.BackColor = Color.FromArgb(30, 0, 0);
                followingLabel.ForeColor = Color.LightGreen;
                followingLabel.Font = new Font("Microsoft Sans Serif", 11, FontStyle.Bold);
                followingLabel.BorderStyle = BorderStyle.FixedSingle;
                followingLabel.Padding = new Padding(5);
                followingLabel.TextAlign = ContentAlignment.MiddleLeft;
                followingLabel.Cursor = Cursors.Hand;

                panel3.Controls.Add(followingLabel);
                yPosition += 50;
            }

            if (following.Count == 0)
            {
                Label noFollowingLabel = new Label();
                noFollowingLabel.Text = "Not following anyone yet";
                noFollowingLabel.Location = new Point(10, yPosition);
                noFollowingLabel.Size = new Size(panel3.Width - 30, 40);
                noFollowingLabel.ForeColor = Color.Gray;
                noFollowingLabel.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Italic);
                noFollowingLabel.TextAlign = ContentAlignment.MiddleCenter;
                panel3.Controls.Add(noFollowingLabel);
            }

            panel3.ResumeLayout();
            panel3.Refresh();
            panel3.Invalidate();

        }
        private void LoadFriendsAlphabetical()
        {
            panel3.Visible = true;
            panel3.AutoScroll = true;
            panel3.BringToFront();

            userLL userList = new userLL();
            userList.LoadFromDatabase();
            userBL currentUser = userList.FindUserByUsername(SessionManager.Username);

            if (currentUser == null)
            {
                MessageBox.Show($"Current user '{SessionManager.Username}' not found in user list!");
                var allUsers = userList.GetAllUsers();
                foreach (var user in allUsers)
                {
                    Console.WriteLine($"  - {user.Username} (ID: {user.UserId})");
                }
                return;
            }

            friendLL friendsList = new friendLL();
            friendsList.LoadFromDatabase();

            List<userBL> sortedFriends = friendsList.GetFriendsSortedByUsername(currentUser.UserId);
            DisplayFriendsInProfile(sortedFriends);
        }
        private void DisplayFriendsInProfile(List<userBL> friends)
        {
            panel3.AutoScroll = true;
            panel3.Visible = true;
            panel3.BringToFront();

            panel3.SuspendLayout();
            panel3.Controls.Clear();

            int yPosition = 10;

            if (friends == null || friends.Count == 0)
            {
                Label noFriendsLabel = new Label();
                noFriendsLabel.Text = "No mutual friends yet. Follow people who follow you back!";
                noFriendsLabel.Location = new Point(10, yPosition);
                noFriendsLabel.Size = new Size(panel3.Width - 30, 40);
                noFriendsLabel.AutoSize = false;
                noFriendsLabel.ForeColor = Color.Gray;
                noFriendsLabel.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Italic);
                noFriendsLabel.TextAlign = ContentAlignment.MiddleCenter;
                panel3.Controls.Add(noFriendsLabel);
            }
            else
            {
                for (int i = 0; i < friends.Count; i++)
                {
                    userBL friend = friends[i];

                    Label friendLabel = new Label();
                    friendLabel.Name = $"friendLabel{i + 1}";
                    friendLabel.Text = $"👤 {friend.Username}";
                    friendLabel.Location = new Point(10, yPosition);
                    friendLabel.Size = new Size(panel3.Width - 30, 40);
                    friendLabel.AutoSize = false;
                    friendLabel.BackColor = Color.FromArgb(30, 0, 0);
                    friendLabel.ForeColor = Color.LightBlue;
                    friendLabel.Font = new Font("Microsoft Sans Serif", 11, FontStyle.Bold);
                    friendLabel.BorderStyle = BorderStyle.FixedSingle;
                    friendLabel.Padding = new Padding(5);
                    friendLabel.TextAlign = ContentAlignment.MiddleLeft;
                    friendLabel.Cursor = Cursors.Hand;
                    friendLabel.Tag = friend;

                    panel3.Controls.Add(friendLabel);
                    yPosition += 50;

                }
            }

            panel3.ResumeLayout();
            panel3.Refresh();
            panel3.Invalidate();
        }
        public void RefreshProfileData()
        {
            bookDatabaseHelperDL.LoadQueueFromDatabase(postQueue);
            userLL freshUserList = new userLL();
            freshUserList.LoadFromDatabase();
            int count = postQueue.CountUserReviews(SessionManager.Username);
            postNo.Text = count.ToString();
            int followersCount = freshUserList.CountUserFollowers(SessionManager.Username);
            followersNo.Text = followersCount.ToString();
            int followingCount = freshUserList.CountUserFollowing(SessionManager.Username);
            followingNo.Text = followingCount.ToString();
            LoadUserBookReviews(true);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadFriendsAlphabetical();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Profile());
        }

        private void profileButton_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Searching());
        }

        private void button7_Click(object sender, EventArgs e)
        {
            NavigateToForm(new trendingPosts());
        }
        private void PostButton_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Feed1());
        }

        private void addPostButton_Click(object sender, EventArgs e)
        {
            NavigateToForm(new BookReview());
        }

        private void EditProfileButton_Click(object sender, EventArgs e)
        {
            NavigateToForm(new EditProfile());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LikeManager.UndoLastAction();
            PostDeleteManager.RefreshAllUI();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            PostDeleteManager.RestoreLastPost();
            PostDeleteManager.RefreshAllUI();
        }
        private void NavigateToForm(Form newForm)
        {
            NavigationStack.Push(this);
            this.Hide();
            newForm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Profile p = new Profile();
            p.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void username_Click(object sender, EventArgs e)
        {

        }
    }
}
