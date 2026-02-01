namespace reviewapp.reviews.UI
{
    partial class Feed1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Feed1));
            this.feedPanel = new System.Windows.Forms.Panel();
            this.sidePanel = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.addPostButton = new System.Windows.Forms.Button();
            this.PostButton = new System.Windows.Forms.Button();
            this.searchButton = new System.Windows.Forms.Button();
            this.profileButton = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.feedPanel.SuspendLayout();
            this.sidePanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // feedPanel
            // 
            this.feedPanel.AutoScroll = true;
            this.feedPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.feedPanel.Controls.Add(this.sidePanel);
            this.feedPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.feedPanel.Location = new System.Drawing.Point(0, 0);
            this.feedPanel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.feedPanel.Name = "feedPanel";
            this.feedPanel.Size = new System.Drawing.Size(1318, 684);
            this.feedPanel.TabIndex = 2;
            this.feedPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.feedPanel_Paint);
            // 
            // sidePanel
            // 
            this.sidePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sidePanel.Controls.Add(this.button2);
            this.sidePanel.Controls.Add(this.button1);
            this.sidePanel.Controls.Add(this.button7);
            this.sidePanel.Controls.Add(this.addPostButton);
            this.sidePanel.Controls.Add(this.PostButton);
            this.sidePanel.Controls.Add(this.searchButton);
            this.sidePanel.Controls.Add(this.profileButton);
            this.sidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidePanel.Location = new System.Drawing.Point(0, 0);
            this.sidePanel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Size = new System.Drawing.Size(111, 684);
            this.sidePanel.TabIndex = 20;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Tan;
            this.button1.Font = new System.Drawing.Font("Modern No. 20", 7.999999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button1.Location = new System.Drawing.Point(12, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(84, 42);
            this.button1.TabIndex = 5;
            this.button1.Text = "Sort Feed";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button7
            // 
            this.button7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.ImageIndex = 4;
            this.button7.ImageList = this.imageList1;
            this.button7.Location = new System.Drawing.Point(11, 509);
            this.button7.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(85, 61);
            this.button7.TabIndex = 4;
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "add post.png");
            this.imageList1.Images.SetKeyName(1, "posts.png");
            this.imageList1.Images.SetKeyName(2, "search.png");
            this.imageList1.Images.SetKeyName(3, "WhatsApp Image 2025-11-20 at 6.59.31 AM.jpeg");
            this.imageList1.Images.SetKeyName(4, "Screenshot 2025-11-22 145450.png");
            // 
            // addPostButton
            // 
            this.addPostButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addPostButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addPostButton.ImageIndex = 0;
            this.addPostButton.ImageList = this.imageList1;
            this.addPostButton.Location = new System.Drawing.Point(11, 421);
            this.addPostButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.addPostButton.Name = "addPostButton";
            this.addPostButton.Size = new System.Drawing.Size(85, 61);
            this.addPostButton.TabIndex = 3;
            this.addPostButton.UseVisualStyleBackColor = true;
            this.addPostButton.Click += new System.EventHandler(this.addPostButton_Click);
            // 
            // PostButton
            // 
            this.PostButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PostButton.FlatAppearance.BorderSize = 0;
            this.PostButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PostButton.ImageIndex = 1;
            this.PostButton.ImageList = this.imageList1;
            this.PostButton.Location = new System.Drawing.Point(11, 226);
            this.PostButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.PostButton.Name = "PostButton";
            this.PostButton.Size = new System.Drawing.Size(85, 61);
            this.PostButton.TabIndex = 2;
            this.PostButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PostButton.UseVisualStyleBackColor = true;
            this.PostButton.Click += new System.EventHandler(this.PostButton_Click);
            // 
            // searchButton
            // 
            this.searchButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.searchButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchButton.ImageIndex = 2;
            this.searchButton.ImageList = this.imageList1;
            this.searchButton.Location = new System.Drawing.Point(11, 324);
            this.searchButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(85, 61);
            this.searchButton.TabIndex = 1;
            this.searchButton.UseVisualStyleBackColor = true;
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            // 
            // profileButton
            // 
            this.profileButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.profileButton.FlatAppearance.BorderSize = 0;
            this.profileButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.profileButton.ImageIndex = 3;
            this.profileButton.ImageList = this.imageList1;
            this.profileButton.Location = new System.Drawing.Point(11, 127);
            this.profileButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.profileButton.Name = "profileButton";
            this.profileButton.Size = new System.Drawing.Size(85, 61);
            this.profileButton.TabIndex = 0;
            this.profileButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.profileButton.UseVisualStyleBackColor = true;
            this.profileButton.Click += new System.EventHandler(this.profileButton_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Tan;
            this.button2.Font = new System.Drawing.Font("Modern No. 20", 7.999999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button2.Location = new System.Drawing.Point(12, 639);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(84, 32);
            this.button2.TabIndex = 6;
            this.button2.Text = "Back";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Feed1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1318, 684);
            this.Controls.Add(this.feedPanel);
            this.Name = "Feed1";
            this.Text = "Feed1";
            this.feedPanel.ResumeLayout(false);
            this.sidePanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel feedPanel;
        private System.Windows.Forms.Panel sidePanel;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button addPostButton;
        private System.Windows.Forms.Button PostButton;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.Button profileButton;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}