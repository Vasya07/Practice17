using CosmicLodge.Helpers;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace CosmicLodge.Views
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            LoadUsers();
            LoadProducts();
            LoadStats();
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        private void LoadUsers()
        {
            UsersGrid.ItemsSource = Core.Context.Users.ToList();
        }

        private void LoadProducts()
        {
            var products = Core.Context.Products.ToList();
            ProductsGrid.ItemsSource = products;
        }

        private void LoadStats()
        {
            var totalUsers = Core.Context.Users.Count();
            var totalClients = Core.Context.Users.Count(u => u.Role == 1);
            var totalMasters = Core.Context.Users.Count(u => u.Role == 2);
            var totalProducts = Core.Context.Products.Count();
            var totalServices = Core.Context.Services.Count();
            var totalAppointments = Core.Context.Appointments.Count();
            var totalRevenue = Core.Context.Appointments
                .Where(a => a.Status == 2)
                .Sum(a => (decimal?)a.Services.Price) ?? 0;
            var totalOrders = Core.Context.Orders.Count();
            var totalOrderRevenue = Core.Context.Orders.Sum(o => (decimal?)o.TotalAmount) ?? 0;

            var stats = $"СТАТИСТИКА СИСТЕМЫ\n\n";
            stats += $"ПОЛЬЗОВАТЕЛИ:\n";
            stats += $"  Всего: {totalUsers}\n";
            stats += $"  Клиентов: {totalClients}\n";
            stats += $"  Мастеров: {totalMasters}\n\n";
            stats += $"УСЛУГИ И ТОВАРЫ:\n";
            stats += $"  Услуг: {totalServices}\n";
            stats += $"  Товаров: {totalProducts}\n\n";
            stats += $"ЗАПИСИ:\n";
            stats += $"  Всего записей: {totalAppointments}\n";
            stats += $"  Выручка от услуг: {totalRevenue:C}\n\n";
            stats += $"ЗАКАЗЫ:\n";
            stats += $"  Всего заказов: {totalOrders}\n";
            stats += $"  Выручка от товаров: {totalOrderRevenue:C}\n";
            stats += $"  Общая выручка: {(totalRevenue + totalOrderRevenue):C}\n";

            StatsText.Text = stats;
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Новый пользователь",
                Width = 400,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(10) };

            stack.Children.Add(new TextBlock { Text = "ФИО:", FontWeight = FontWeights.Bold });
            var fullNameBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(fullNameBox);

            stack.Children.Add(new TextBlock { Text = "Телефон:", FontWeight = FontWeights.Bold });
            var phoneBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(phoneBox);

            stack.Children.Add(new TextBlock { Text = "Логин:", FontWeight = FontWeights.Bold });
            var loginBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(loginBox);

            stack.Children.Add(new TextBlock { Text = "Пароль:", FontWeight = FontWeights.Bold });
            var passwordBox = new System.Windows.Controls.PasswordBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(passwordBox);

            stack.Children.Add(new TextBlock { Text = "Роль:", FontWeight = FontWeights.Bold });
            var roleCombo = new ComboBox
            {
                ItemsSource = new[] { 1, 2, 3, 4 },
                Margin = new Thickness(0, 5, 0, 5)
            };
            stack.Children.Add(roleCombo);

            var saveBtn = new Button { Content = "Создать", Margin = new Thickness(0, 10, 0, 0), Height = 35 };
            saveBtn.Click += (s, args) =>
            {
                var user = new Users
                {
                    FullName = fullNameBox.Text,
                    Phone = phoneBox.Text,
                    Login = loginBox.Text,
                    PasswordHash = HashPassword(passwordBox.Password),
                    Role = (int)roleCombo.SelectedItem,
                    IsFrozen = false,
                    CreatedAt = DateTime.Now
                };
                Core.Context.Users.Add(user);
                Core.Context.SaveChanges();
                LoadUsers();
                dialog.Close();
                MessageBox.Show("Пользователь добавлен", "Успех", MessageBoxButton.OK);
            };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;
            dialog.ShowDialog();
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            var user = UsersGrid.SelectedItem as Users;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя", "Информация", MessageBoxButton.OK);
                return;
            }

            var dialog = new Window
            {
                Title = "Редактирование пользователя",
                Width = 400,
                Height = 350,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(10) };

            stack.Children.Add(new TextBlock { Text = "ФИО:", FontWeight = FontWeights.Bold });
            var fullNameBox = new TextBox { Text = user.FullName, Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(fullNameBox);

            stack.Children.Add(new TextBlock { Text = "Телефон:", FontWeight = FontWeights.Bold });
            var phoneBox = new TextBox { Text = user.Phone, Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(phoneBox);

            stack.Children.Add(new TextBlock { Text = "Роль:", FontWeight = FontWeights.Bold });
            var roleCombo = new ComboBox
            {
                ItemsSource = new[] { 1, 2, 3, 4 },
                SelectedItem = user.Role,
                Margin = new Thickness(0, 5, 0, 5)
            };
            stack.Children.Add(roleCombo);

            var saveBtn = new Button { Content = "Сохранить", Margin = new Thickness(0, 10, 0, 0), Height = 35 };
            saveBtn.Click += (s, args) =>
            {
                user.FullName = fullNameBox.Text;
                user.Phone = phoneBox.Text;
                user.Role = (int)roleCombo.SelectedItem;
                Core.Context.SaveChanges();
                LoadUsers();
                dialog.Close();
                MessageBox.Show("Данные обновлены", "Успех", MessageBoxButton.OK);
            };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;
            dialog.ShowDialog();
        }

        private void ToggleFreezeUser_Click(object sender, RoutedEventArgs e)
        {
            var user = UsersGrid.SelectedItem as Users;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя", "Информация", MessageBoxButton.OK);
                return;
            }

            user.IsFrozen = !user.IsFrozen;
            Core.Context.SaveChanges();
            LoadUsers();
            MessageBox.Show($"Пользователь {(user.IsFrozen ? "заморожен" : "разморожен")}", "Успех", MessageBoxButton.OK);
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция добавления товара", "Информация", MessageBoxButton.OK);
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция редактирования товара", "Информация", MessageBoxButton.OK);
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция удаления товара", "Информация", MessageBoxButton.OK);
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Выйти из аккаунта?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                SessionManager.Logout();
                Close();
            }
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}