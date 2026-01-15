using System;
using System.Windows.Forms;
using BLL.Interfaces;
using Entity.Entities;

namespace UI.Forms
{
    public partial class LoginForm : Form
    {
        private readonly IAuthService _authService;

        public User? LoggedInUser { get; private set; }

        public LoginForm(IAuthService authService)
        {
            InitializeComponent();
            _authService = authService;

            txtPassword.UseSystemPasswordChar = true;
        }

        private async void LoginForm_Load(object sender, EventArgs e)
        {
            // tạo admin lần đầu nếu DB chưa có user
            await _authService.EnsureAdminSeedAsync();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var user = await _authService.LoginAsync(txtUsername.Text, txtPassword.Text);
                if (user == null)
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu.");
                    return;
                }

                LoggedInUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
