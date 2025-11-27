using System.Windows.Forms;

namespace PhanPhuocHieu_21231100955
{
    public partial class Register : Form
    {
        public Register()
        {

            InitializeComponent();
            this.textBox2.UseSystemPasswordChar = true;
            this.textBox3.UseSystemPasswordChar = true;
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
}