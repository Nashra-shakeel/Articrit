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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace reviewapp
{
    public partial class SignIn : Form
    {
        public SignIn()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox2.Text;
            string password = textBox1.Text;
            SessionManager.Username = username;
            SessionManager.UserID = SessionManager.userid();
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password!");
                return;
            }

            userDL su = new userDL(username, password,null,null);

            if (!su.UsernameExists())
            {
                MessageBox.Show("Username does not exist. Please check your username or sign up.");
                return;
            }

            int userId = su.Signin();
            if (userId == -1)
            {
                MessageBox.Show("Incorrect password. Please try again.");
                return;
            }

            MessageBox.Show("Login successful!");
            NavigateToForm(new Profile());
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigateToForm(new ForgetPassword());
        }
        private void NavigateToForm(Form newForm)
        {
            NavigationStack.Push(this);
            this.Hide();
            newForm.Show();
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
    }
}
