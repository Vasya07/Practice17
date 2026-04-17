using CosmicLodge.Helpers;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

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
            var products = Core.Context.Products
                .Include("ProductTypes")
                .Include("Manufacturers")
                .ToList();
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

            var stats = $"СТАТИСТИКА\n\n";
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

        #region Пользователи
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
        #endregion

        #region Товары
        #region Товары
        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Новый товар",
                Width = 400,
                Height = 450,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(10) };

            stack.Children.Add(new TextBlock { Text = "Название:", FontWeight = FontWeights.Bold });
            var nameBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(nameBox);

            stack.Children.Add(new TextBlock { Text = "Цена:", FontWeight = FontWeights.Bold });
            var priceBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(priceBox);

            stack.Children.Add(new TextBlock { Text = "Остаток:", FontWeight = FontWeights.Bold });
            var stockBox = new TextBox { Text = "0", Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(stockBox);

            stack.Children.Add(new TextBlock { Text = "Тип товара:", FontWeight = FontWeights.Bold });
            var typeCombo = new ComboBox
            {
                ItemsSource = Core.Context.ProductTypes.ToList(),
                DisplayMemberPath = "Name",
                SelectedValuePath = "Id",
                Margin = new Thickness(0, 5, 0, 5)
            };
            stack.Children.Add(typeCombo);

            stack.Children.Add(new TextBlock { Text = "Производитель:", FontWeight = FontWeights.Bold });
            var manufacturerBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(manufacturerBox);

            stack.Children.Add(new TextBlock { Text = "Описание:", FontWeight = FontWeights.Bold });
            var descBox = new TextBox { Height = 60, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(descBox);

            var saveBtn = new Button { Content = "Создать", Margin = new Thickness(0, 10, 0, 0), Height = 35 };
            saveBtn.Click += (s, args) =>
            {
                if (string.IsNullOrWhiteSpace(nameBox.Text))
                {
                    MessageBox.Show("Введите название товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(priceBox.Text, out decimal price))
                {
                    MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(stockBox.Text, out int stock))
                {
                    MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (typeCombo.SelectedItem == null)
                {
                    MessageBox.Show("Выберите тип товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(manufacturerBox.Text))
                {
                    MessageBox.Show("Введите производителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var manufacturer = Core.Context.Manufacturers.FirstOrDefault(m => m.Name == manufacturerBox.Text);
                if (manufacturer == null)
                {
                    manufacturer = new Manufacturers
                    {
                        Name = manufacturerBox.Text,
                        Country = ""
                    };
                    Core.Context.Manufacturers.Add(manufacturer);
                    Core.Context.SaveChanges();
                }

                var product = new Products
                {
                    Name = nameBox.Text,
                    Price = price,
                    Discount = 0,
                    StockQuantity = stock,
                    ProductTypeId = (int)typeCombo.SelectedValue,
                    ManufacturerId = manufacturer.Id,
                    Description = descBox.Text,
                    IsAvailable = true,
                    Rating = 0
                };
                Core.Context.Products.Add(product);
                Core.Context.SaveChanges();
                LoadProducts();
                dialog.Close();
                MessageBox.Show("Товар добавлен", "Успех", MessageBoxButton.OK);
            };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;
            dialog.ShowDialog();
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductsGrid.SelectedItem as Products;
            if (product == null)
            {
                MessageBox.Show("Выберите товар", "Информация", MessageBoxButton.OK);
                return;
            }

            var dialog = new Window
            {
                Title = "Редактирование товара",
                Width = 400,
                Height = 450,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(10) };

            stack.Children.Add(new TextBlock { Text = "Название:", FontWeight = FontWeights.Bold });
            var nameBox = new TextBox { Text = product.Name, Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(nameBox);

            stack.Children.Add(new TextBlock { Text = "Цена:", FontWeight = FontWeights.Bold });
            var priceBox = new TextBox { Text = product.Price.ToString(), Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(priceBox);

            stack.Children.Add(new TextBlock { Text = "Остаток:", FontWeight = FontWeights.Bold });
            var stockBox = new TextBox { Text = product.StockQuantity.ToString(), Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(stockBox);

            stack.Children.Add(new TextBlock { Text = "Тип товара:", FontWeight = FontWeights.Bold });
            var typeCombo = new ComboBox
            {
                ItemsSource = Core.Context.ProductTypes.ToList(),
                DisplayMemberPath = "Name",
                SelectedValuePath = "Id",
                SelectedItem = product.ProductTypes,
                Margin = new Thickness(0, 5, 0, 5)
            };
            stack.Children.Add(typeCombo);

            stack.Children.Add(new TextBlock { Text = "Производитель:", FontWeight = FontWeights.Bold });
            var manufacturerBox = new TextBox { Text = product.Manufacturers?.Name ?? "", Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(manufacturerBox);

            stack.Children.Add(new TextBlock { Text = "Описание:", FontWeight = FontWeights.Bold });
            var descBox = new TextBox { Text = product.Description, Height = 60, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(descBox);

            var saveBtn = new Button { Content = "Сохранить", Margin = new Thickness(0, 10, 0, 0), Height = 35 };
            saveBtn.Click += (s, args) =>
            {
                if (string.IsNullOrWhiteSpace(nameBox.Text))
                {
                    MessageBox.Show("Введите название товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(priceBox.Text, out decimal price))
                {
                    MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(stockBox.Text, out int stock))
                {
                    MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (typeCombo.SelectedItem == null)
                {
                    MessageBox.Show("Выберите тип товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(manufacturerBox.Text))
                {
                    MessageBox.Show("Введите производителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var manufacturer = Core.Context.Manufacturers.FirstOrDefault(m => m.Name == manufacturerBox.Text);
                if (manufacturer == null)
                {
                    manufacturer = new Manufacturers
                    {
                        Name = manufacturerBox.Text,
                        Country = ""
                    };
                    Core.Context.Manufacturers.Add(manufacturer);
                    Core.Context.SaveChanges();
                }

                product.Name = nameBox.Text;
                product.Price = price;
                product.StockQuantity = stock;
                product.ProductTypeId = (int)typeCombo.SelectedValue;
                product.ManufacturerId = manufacturer.Id;
                product.Description = descBox.Text;
                Core.Context.SaveChanges();
                LoadProducts();
                dialog.Close();
                MessageBox.Show("Товар обновлён", "Успех", MessageBoxButton.OK);
            };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;
            dialog.ShowDialog();
        }
        #endregion

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductsGrid.SelectedItem as Products;
            if (product == null)
            {
                MessageBox.Show("Выберите товар", "Информация", MessageBoxButton.OK);
                return;
            }

            if (MessageBox.Show($"Удалить товар '{product.Name}'?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Core.Context.Products.Remove(product);
                Core.Context.SaveChanges();
                LoadProducts();
                MessageBox.Show("Товар удалён", "Успех", MessageBoxButton.OK);
            }
        }

        private void ToggleProductAvailable_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductsGrid.SelectedItem as Products;
            if (product == null)
            {
                MessageBox.Show("Выберите товар", "Информация", MessageBoxButton.OK);
                return;
            }

            product.IsAvailable = !product.IsAvailable;
            Core.Context.SaveChanges();
            LoadProducts();
            MessageBox.Show($"Товар {(product.IsAvailable ? "доступен" : "заморожен")}", "Успех", MessageBoxButton.OK);
        }
        #endregion

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Выйти из аккаунта?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                SessionManager.Logout();
                Close();
            }
        }
        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            var user = UsersGrid.SelectedItem as Users;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя", "Информация", MessageBoxButton.OK);
                return;
            }

            if (SessionManager.CurrentUser != null && user.Id == SessionManager.CurrentUser.Id)
            {
                MessageBox.Show("Нельзя удалить свою учётную запись", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить пользователя '{user.FullName}' (логин: {user.Login})?\n\nВНИМАНИЕ: Все связанные записи, заказы и корзина будут удалены!",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var cartItems = Core.Context.CartItems.Where(c => c.UserId == user.Id).ToList();
                    Core.Context.CartItems.RemoveRange(cartItems);
                    var orders = Core.Context.Orders.Where(o => o.UserId == user.Id).ToList();
                    foreach (var order in orders)
                    {
                        var orderItems = Core.Context.OrderItems.Where(oi => oi.OrderId == order.Id).ToList();
                        Core.Context.OrderItems.RemoveRange(orderItems);
                    }
                    Core.Context.Orders.RemoveRange(orders);
                    var appointments = Core.Context.Appointments.Where(a => a.ClientId == user.Id).ToList();
                    Core.Context.Appointments.RemoveRange(appointments);
                    var masterServices = Core.Context.MasterServices.Where(ms => ms.MasterId == user.Id).ToList();
                    Core.Context.MasterServices.RemoveRange(masterServices);
                    Core.Context.Users.Remove(user);

                    Core.Context.SaveChanges();

                    LoadUsers();
                    MessageBox.Show("Пользователь удалён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}