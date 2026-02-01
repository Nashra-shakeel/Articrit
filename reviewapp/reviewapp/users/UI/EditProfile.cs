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
using reviewapp.users.DL;

namespace reviewapp
{
    public partial class EditProfile : Form
    {
        private userDL currentUser;

        public EditProfile()
        {
            InitializeComponent();
            LoadCurrentUser();
            LoadUserData();
            panel3.Visible = false;
        }

        private void LoadCurrentUser()
        {
            currentUser = userBL.UserList.FindUserByUsername(SessionManager.Username) as userDL;
            if (currentUser == null)
            {
                MessageBox.Show("User not found!");
                this.Close();
                return;
            }
        }

        private void LoadUserData()
        {
            textBox2.Text = currentUser.Username;
            textBox3.Text = currentUser.Email;
            textBox1.Text = currentUser.Bio;
            if (!currentUser.CanChangeUsername())
            {
                int daysRemaining = currentUser.DaysUntilNextUsernameChange();
                MessageBox.Show($"You can change your username in {daysRemaining} days.", "Username Change Restricted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox2.Enabled = false;
                textBox2.BackColor = Color.LightGray;
            }
            else
            {
                textBox2.Enabled = true;
                textBox2.BackColor = SystemColors.Window;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete your account?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                userDL dl = new userDL(null, null, null, null);
                bool check = dl.DeleteUser();
                if (check)
                {
                    MessageBox.Show("Account deleted.");
                    this.Close();
                    FrontPage frontPage = new FrontPage();
                    frontPage.Show();
                }
                else
                {
                    MessageBox.Show("Account deletetion failed.");
                }
            }
            else
            {
                MessageBox.Show("Account deletion canceled.");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void changePasswordButton_Click(object sender, EventArgs e)
        {
            panel3.Visible = true;
            button1.Visible = false;
            string oldP =textBox4.Text;
            string newP = textBox5.Text;
            if (string.IsNullOrEmpty(oldP))
            {
                MessageBox.Show("Please enter your current password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(newP))
            {
                MessageBox.Show("Please enter a new password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to change your password?", "Confirm Password Change", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


            if (result != DialogResult.Yes)
            {
                button1.Visible = true;
                return;

            }
            if (currentUser.ChangePassword(oldP, newP))
            {
                MessageBox.Show("Password changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                panel3.Visible = false;
                button1.Visible = true;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string newUsername = textBox2.Text.Trim();
            string newEmail = textBox3.Text.Trim();
            string newBio = textBox1.Text.Trim();
            if (newBio != currentUser.Bio)
            {
                currentUser.UpdateBio(newBio);
            }
            if (newEmail != currentUser.Email)
            {
                currentUser.UpdateEmail(newEmail);
            }
            if (newUsername != currentUser.Username)
            {
                if (currentUser.CanChangeUsername())
                {
                    currentUser.UpdateUsername(newUsername);
                }
                else
                {
                    int daysRemaining = currentUser.DaysUntilNextUsernameChange();
                    MessageBox.Show($"You can change your username in {daysRemaining} days.", "Cannot Change Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            MessageBox.Show("Profile updated successfully!");
            LoadUserData();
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
    }
}