using System.Linq;
using System.Windows;
using CosmicLodge.Helpers;

namespace CosmicLodge.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginBox.Text.Trim();
            var password = PasswordBox.Password.Trim();
            var user = Core.Context.Users.FirstOrDefault(u => u.Login == login && u.PasswordHash == password);

            if (user != null && !user.IsFrozen)
            {
                SessionManager.CurrentUser = user;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}