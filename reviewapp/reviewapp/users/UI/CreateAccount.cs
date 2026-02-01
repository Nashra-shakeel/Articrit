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

namespace reviewapp
{
    public partial class CreateAccount : Form
    {
        public CreateAccount()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox2.Text;
            string email = textBox3.Text;
            string password = textBox1.Text;
            SessionManager.Username = username;
            SessionManager.Email = email;
            SessionManager.UserID = SessionManager.userid();


            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter all fields!");
                return;
            }


            if (!userDL.ValidEmail(email))
            {
                MessageBox.Show("Invalid email format. Please include a valid '@' symbol at appropriate place.");
                return;
            }

            if (!userDL.ValidPass(password))
            {
                MessageBox.Show("Password must have uppercase, lowercase, number, and special character.");
                return;
            }

            userDL su = new userDL(username, password, email,null);

            if (su.UsernameExists())
            {
                MessageBox.Show("Username is already taken. Please choose a different one.");
                return;
            }
            else if (su.EmailExists())
            {
                MessageBox.Show("This email is already registered. Try logging in or use another email.");
                return;
            }

            bool done = su.Signup();

            if (done)
            {
                MessageBox.Show("Account created successfully!");
                NavigateToForm(new Profile());
            }
            else
            {
                MessageBox.Show("Signup failed! Please try again.");
                return;
            }
        }
        private void NavigateToForm(Form newForm)
        {
            NavigationStack.Push(this);
            this.Hide();
            newForm.Show();
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form previousFormData = NavigationStack.Pop();

            if (previousFormData != null)
            {
                this.Hide();
                previousFormData.Show(); // Show the stored instance
            }
            else
            {
                MessageBox.Show("No previous page!");
            }
        }
    }
}
