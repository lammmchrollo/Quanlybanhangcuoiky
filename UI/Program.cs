using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using UI.CompositionRoot;
using UI.Forms;

namespace UI
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ServiceProvider = DependencyConfig.BuildServiceProvider();

            var login = ServiceProvider.GetRequiredService<LoginForm>();
            var result = login.ShowDialog();

            if (result != DialogResult.OK)
                return; // thoát app

            // Nếu muốn dùng thông tin user đang đăng nhập:
            // var user = login.LoggedInUser;

            Application.Run(ServiceProvider.GetRequiredService<MainForm>());
        }
    }
}
