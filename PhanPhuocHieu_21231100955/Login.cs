// Trong file Login.cs
namespace PhanPhuocHieu_21231100955
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        private void btnRegister_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {

            Register registerForm = new Register();
            registerForm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}