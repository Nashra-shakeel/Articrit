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
    public partial class FrontPage : Form
    {
        public FrontPage()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            NavigateToForm(new SignIn());
        }
        private void NavigateToForm(Form newForm)
        {
            NavigationStack.Push(this);
            this.Hide();
            newForm.Show();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            NavigateToForm(new CreateAccount());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Leave(object sender, EventArgs e)
        {

        }

        private void FrontPage_FormClosing(object sender, FormClosingEventArgs e)
        {
            PostDeleteManager.PermanentDeleteAll();
        }
    }
}
