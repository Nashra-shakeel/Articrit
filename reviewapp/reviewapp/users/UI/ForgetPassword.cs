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
    public partial class ForgetPassword : Form
    {
        public ForgetPassword()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string user = textBox2.Text;
            string pass = textBox1.Text;
            string email=textBox2.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please fill in both username and new password.");
                return;
            }

            userDL u = new userDL(user, pass,email,null);

            if (!(u.UsernameExists()))
            {
                MessageBox.Show("User not found.");
                return;
            }
            string oldPass = userDL.GetPasswordByUsernameAndEmail(user,email);
            string newpass = userDL.GetHashed(pass);
            if (oldPass == newpass)
            {
                MessageBox.Show("New password cannot be the same as the old password.");
                return;
            }

            if (!userDL.ValidPass(pass))
            {
                MessageBox.Show("Password must have uppercase, lowercase, number, and special character.");
                return;
            }

            bool done = u.ForgotPass();
            if (done)
            {
                MessageBox.Show("Password Updated!");
                NavigateToForm(new SignIn());

            }

            else
            {
                MessageBox.Show("Failed to Update Password!");
            }
        }
        private void NavigateToForm(Form newForm)
        {
            NavigationStack.Push(this);
            this.Hide();
            newForm.Show();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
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
    }
}
