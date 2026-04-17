using CosmicLodge.Helpers;
using System.Linq;
using System.Windows;

namespace CosmicLodge.Views
{
    public partial class AccountWindow : Window
    {
        public AccountWindow()
        {
            InitializeComponent();
            LoadUserData();
            LoadAppointments();
            LoadOrders();
        }

        private void LoadUserData()
        {
            if (SessionManager.CurrentUser != null)
            {
                FullNameText.Text = SessionManager.CurrentUser.FullName;
                PhoneText.Text = SessionManager.CurrentUser.Phone;
                LoginText.Text = SessionManager.CurrentUser.Login;
                RoleText.Text = SessionManager.CurrentUser.Role.ToString();
            }
        }

        private void LoadAppointments()
        {
            var appointments = Core.Context.Appointments
                .Where(a => a.ClientId == SessionManager.CurrentUser.Id)
                .ToList();

            AppointmentsGrid.ItemsSource = appointments;
        }

        private void LoadOrders()
        {
            var orders = Core.Context.Orders
                .Where(o => o.UserId == SessionManager.CurrentUser.Id)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            OrdersGrid.ItemsSource = orders;
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Выйти из аккаунта?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                SessionManager.Logout();
                DialogResult = true;
                Close();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}