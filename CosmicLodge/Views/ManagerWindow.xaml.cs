using CosmicLodge.Helpers;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CosmicLodge.Views
{
    public partial class ManagerWindow : Window
    {
        public ManagerWindow()
        {
            InitializeComponent();
            LoadMasters();
            LoadAppointments();
            LoadOrders();
            LoadProducts();
            LoadManufacturers();
            LoadProductTypes();
            LoadServices();
        }

        #region Загрузка данных
        private void LoadMasters()
        {
            var masters = Core.Context.Users
                .Where(u => u.Role == 2)
                .ToList();

            var mastersList = new System.Collections.Generic.List<Users>();
            mastersList.Add(new Users { Id = 0, FullName = "Все мастера" });
            mastersList.AddRange(masters);

            MasterFilter.ItemsSource = mastersList;
            MasterFilter.DisplayMemberPath = "FullName";
            MasterFilter.SelectedValuePath = "Id";
            MasterFilter.SelectedIndex = 0;
        }

        private void LoadAppointments()
        {
            var query = Core.Context.Appointments.AsQueryable();

            if (MasterFilter.SelectedItem is Users selectedMaster && selectedMaster.Id != 0)
            {
                query = query.Where(a => a.MasterId == selectedMaster.Id);
            }

            if (DateFilter.SelectedDate.HasValue)
            {
                var date = DateFilter.SelectedDate.Value.Date;
                var nextDay = date.AddDays(1);
                query = query.Where(a => a.AppointmentDateTime >= date && a.AppointmentDateTime < nextDay);
            }

            var result = query.OrderByDescending(a => a.AppointmentDateTime).ToList();
            AppointmentsGrid.ItemsSource = result;
        }

        private void LoadOrders()
        {
            var orders = Core.Context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToList();
            OrdersGrid.ItemsSource = orders;
        }

        private void LoadProducts()
        {
            var products = Core.Context.Products.ToList();
            ProductsGrid.ItemsSource = products;
        }

        private void LoadManufacturers()
        {
            ManufacturersGrid.ItemsSource = Core.Context.Manufacturers.ToList();
        }

        private void LoadProductTypes()
        {
            ProductTypesGrid.ItemsSource = Core.Context.ProductTypes.ToList();
        }

        private void LoadServices()
        {
            ServicesGrid.ItemsSource = Core.Context.Services.ToList();
        }
        #endregion

        #region Записи
        private void AddAppointment_Click(object sender, RoutedEventArgs e)
        {
            var createWindow = new CreateAppointmentWindow();
            if (createWindow.ShowDialog() == true)
            {
                LoadAppointments();
            }
        }

        private void EditAppointment_Click(object sender, RoutedEventArgs e)
        {
            var appointment = AppointmentsGrid.SelectedItem as Appointments;
            if (appointment == null)
            {
                MessageBox.Show("Выберите запись", "Информация", MessageBoxButton.OK);
                return;
            }

            var editWindow = new EditAppointmentWindow(appointment);
            if (editWindow.ShowDialog() == true && editWindow.IsSaved)
            {
                LoadAppointments();
            }
        }

        private void CancelAppointment_Click(object sender, RoutedEventArgs e)
        {
            var appointment = AppointmentsGrid.SelectedItem as Appointments;
            if (appointment == null)
            {
                MessageBox.Show("Выберите запись", "Информация", MessageBoxButton.OK);
                return;
            }

            if (MessageBox.Show($"Отменить запись от {appointment.AppointmentDateTime:dd.MM.yyyy HH:mm}?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                appointment.Status = 3;
                Core.Context.SaveChanges();
                LoadAppointments();
                MessageBox.Show("Запись отменена", "Успех", MessageBoxButton.OK);
            }
        }
        #endregion

        #region Заказы
        private void CompleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var order = OrdersGrid.SelectedItem as Orders;
            if (order == null)
            {
                MessageBox.Show("Выберите заказ", "Информация", MessageBoxButton.OK);
                return;
            }

            if (order.Status == "Выдан")
            {
                MessageBox.Show("Заказ уже выдан", "Информация", MessageBoxButton.OK);
                return;
            }

            if (MessageBox.Show($"Выдать заказ #{order.Id}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                order.Status = "Выдан";
                Core.Context.SaveChanges();
                LoadOrders();
                MessageBox.Show("Заказ отмечен как выданный", "Успех", MessageBoxButton.OK);
            }
        }
        #endregion

        #region Товары
        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Новый товар",
                Width = 400,
                Height = 500,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(10) };

            stack.Children.Add(new TextBlock { Text = "Название:", FontWeight = FontWeights.Bold });
            var nameBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(nameBox);

            stack.Children.Add(new TextBlock { Text = "Цена:", FontWeight = FontWeights.Bold });
            var priceBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(priceBox);

            stack.Children.Add(new TextBlock { Text = "Скидка (%):", FontWeight = FontWeights.Bold });
            var discountBox = new TextBox { Text = "0", Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(discountBox);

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
            var manufacturerCombo = new ComboBox
            {
                ItemsSource = Core.Context.Manufacturers.ToList(),
                DisplayMemberPath = "Name",
                SelectedValuePath = "Id",
                Margin = new Thickness(0, 5, 0, 5)
            };
            stack.Children.Add(manufacturerCombo);

            stack.Children.Add(new TextBlock { Text = "Описание:", FontWeight = FontWeights.Bold });
            var descBox = new TextBox { Height = 60, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(descBox);

            var saveBtn = new Button { Content = "Создать", Margin = new Thickness(0, 10, 0, 0), Height = 35 };
            saveBtn.Click += (s, args) =>
            {
                var product = new Products
                {
                    Name = nameBox.Text,
                    Price = decimal.Parse(priceBox.Text),
                    Discount = decimal.Parse(discountBox.Text),
                    StockQuantity = int.Parse(stockBox.Text),
                    ProductTypeId = (int)typeCombo.SelectedValue,
                    ManufacturerId = (int)manufacturerCombo.SelectedValue,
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
            MessageBox.Show("Функция редактирования товара", "Информация", MessageBoxButton.OK);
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

        private void SetProductDiscount_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductsGrid.SelectedItem as Products;
            if (product == null)
            {
                MessageBox.Show("Выберите товар", "Информация", MessageBoxButton.OK);
                return;
            }

            var dialog = new Window
            {
                Title = "Установка скидки",
                Width = 300,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(10) };
            stack.Children.Add(new TextBlock { Text = "Скидка (%):", FontWeight = FontWeights.Bold });
            var discountBox = new TextBox { Text = product.Discount.ToString(), Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(discountBox);

            var saveBtn = new Button { Content = "Сохранить", Margin = new Thickness(0, 10, 0, 0), Height = 35 };
            saveBtn.Click += (s, args) =>
            {
                product.Discount = decimal.Parse(discountBox.Text);
                Core.Context.SaveChanges();
                LoadProducts();
                dialog.Close();
                MessageBox.Show("Скидка обновлена", "Успех", MessageBoxButton.OK);
            };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;
            dialog.ShowDialog();
        }
        #endregion

        #region Производители
        private void AddManufacturer_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Новый производитель",
                Width = 350,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(10) };
            stack.Children.Add(new TextBlock { Text = "Название:", FontWeight = FontWeights.Bold });
            var nameBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(nameBox);

            stack.Children.Add(new TextBlock { Text = "Страна:", FontWeight = FontWeights.Bold });
            var countryBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(countryBox);

            var saveBtn = new Button { Content = "Создать", Margin = new Thickness(0, 10, 0, 0), Height = 35 };
            saveBtn.Click += (s, args) =>
            {
                var manufacturer = new Manufacturers
                {
                    Name = nameBox.Text,
                    Country = countryBox.Text
                };
                Core.Context.Manufacturers.Add(manufacturer);
                Core.Context.SaveChanges();
                LoadManufacturers();
                dialog.Close();
                MessageBox.Show("Производитель добавлен", "Успех", MessageBoxButton.OK);
            };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;
            dialog.ShowDialog();
        }

        private void EditManufacturer_Click(object sender, RoutedEventArgs e)
        {
            var manufacturer = ManufacturersGrid.SelectedItem as Manufacturers;
            if (manufacturer == null)
            {
                MessageBox.Show("Выберите производителя", "Информация", MessageBoxButton.OK);
                return;
            }

            var dialog = new Window
            {
                Title = "Редактирование производителя",
                Width = 350,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(10) };
            stack.Children.Add(new TextBlock { Text = "Название:", FontWeight = FontWeights.Bold });
            var nameBox = new TextBox { Text = manufacturer.Name, Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(nameBox);

            stack.Children.Add(new TextBlock { Text = "Страна:", FontWeight = FontWeights.Bold });
            var countryBox = new TextBox { Text = manufacturer.Country, Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(countryBox);

            var saveBtn = new Button { Content = "Сохранить", Margin = new Thickness(0, 10, 0, 0), Height = 35 };
            saveBtn.Click += (s, args) =>
            {
                manufacturer.Name = nameBox.Text;
                manufacturer.Country = countryBox.Text;
                Core.Context.SaveChanges();
                LoadManufacturers();
                dialog.Close();
                MessageBox.Show("Производитель обновлён", "Успех", MessageBoxButton.OK);
            };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;
            dialog.ShowDialog();
        }

        private void DeleteManufacturer_Click(object sender, RoutedEventArgs e)
        {
            var manufacturer = ManufacturersGrid.SelectedItem as Manufacturers;
            if (manufacturer == null)
            {
                MessageBox.Show("Выберите производителя", "Информация", MessageBoxButton.OK);
                return;
            }

            if (MessageBox.Show($"Удалить производителя '{manufacturer.Name}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Core.Context.Manufacturers.Remove(manufacturer);
                Core.Context.SaveChanges();
                LoadManufacturers();
                MessageBox.Show("Производитель удалён", "Успех", MessageBoxButton.OK);
            }
        }
        #endregion

        #region Типы товаров
        private void AddProductType_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Новый тип товара",
                Width = 350,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(10) };
            stack.Children.Add(new TextBlock { Text = "Название:", FontWeight = FontWeights.Bold });
            var nameBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(nameBox);

            var saveBtn = new Button { Content = "Создать", Margin = new Thickness(0, 10, 0, 0), Height = 35 };
            saveBtn.Click += (s, args) =>
            {
                var productType = new ProductTypes { Name = nameBox.Text };
                Core.Context.ProductTypes.Add(productType);
                Core.Context.SaveChanges();
                LoadProductTypes();
                dialog.Close();
                MessageBox.Show("Тип товара добавлен", "Успех", MessageBoxButton.OK);
            };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;
            dialog.ShowDialog();
        }

        private void EditProductType_Click(object sender, RoutedEventArgs e)
        {
            var productType = ProductTypesGrid.SelectedItem as ProductTypes;
            if (productType == null)
            {
                MessageBox.Show("Выберите тип товара", "Информация", MessageBoxButton.OK);
                return;
            }

            var dialog = new Window
            {
                Title = "Редактирование типа товара",
                Width = 350,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(10) };
            stack.Children.Add(new TextBlock { Text = "Название:", FontWeight = FontWeights.Bold });
            var nameBox = new TextBox { Text = productType.Name, Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(nameBox);

            var saveBtn = new Button { Content = "Сохранить", Margin = new Thickness(0, 10, 0, 0), Height = 35 };
            saveBtn.Click += (s, args) =>
            {
                productType.Name = nameBox.Text;
                Core.Context.SaveChanges();
                LoadProductTypes();
                dialog.Close();
                MessageBox.Show("Тип товара обновлён", "Успех", MessageBoxButton.OK);
            };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;
            dialog.ShowDialog();
        }

        private void DeleteProductType_Click(object sender, RoutedEventArgs e)
        {
            var productType = ProductTypesGrid.SelectedItem as ProductTypes;
            if (productType == null)
            {
                MessageBox.Show("Выберите тип товара", "Информация", MessageBoxButton.OK);
                return;
            }

            if (MessageBox.Show($"Удалить тип товара '{productType.Name}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Core.Context.ProductTypes.Remove(productType);
                Core.Context.SaveChanges();
                LoadProductTypes();
                MessageBox.Show("Тип товара удалён", "Успех", MessageBoxButton.OK);
            }
        }
        #endregion

        #region Услуги
        private void AddService_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Новая услуга",
                Width = 350,
                Height = 250,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(10) };
            stack.Children.Add(new TextBlock { Text = "Название:", FontWeight = FontWeights.Bold });
            var nameBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(nameBox);

            stack.Children.Add(new TextBlock { Text = "Цена:", FontWeight = FontWeights.Bold });
            var priceBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(priceBox);

            stack.Children.Add(new TextBlock { Text = "Длительность (мин):", FontWeight = FontWeights.Bold });
            var durationBox = new TextBox { Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(durationBox);

            var saveBtn = new Button { Content = "Создать", Margin = new Thickness(0, 10, 0, 0), Height = 35 };
            saveBtn.Click += (s, args) =>
            {
                var service = new Services
                {
                    Name = nameBox.Text,
                    Price = decimal.Parse(priceBox.Text),
                    DurationMinutes = int.Parse(durationBox.Text),
                    IsActive = true
                };
                Core.Context.Services.Add(service);
                Core.Context.SaveChanges();
                LoadServices();
                dialog.Close();
                MessageBox.Show("Услуга добавлена", "Успех", MessageBoxButton.OK);
            };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;
            dialog.ShowDialog();
        }

        private void EditService_Click(object sender, RoutedEventArgs e)
        {
            var service = ServicesGrid.SelectedItem as Services;
            if (service == null)
            {
                MessageBox.Show("Выберите услугу", "Информация", MessageBoxButton.OK);
                return;
            }

            var dialog = new Window
            {
                Title = "Редактирование услуги",
                Width = 350,
                Height = 250,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(10) };
            stack.Children.Add(new TextBlock { Text = "Название:", FontWeight = FontWeights.Bold });
            var nameBox = new TextBox { Text = service.Name, Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(nameBox);

            stack.Children.Add(new TextBlock { Text = "Цена:", FontWeight = FontWeights.Bold });
            var priceBox = new TextBox { Text = service.Price.ToString(), Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(priceBox);

            stack.Children.Add(new TextBlock { Text = "Длительность (мин):", FontWeight = FontWeights.Bold });
            var durationBox = new TextBox { Text = service.DurationMinutes.ToString(), Margin = new Thickness(0, 5, 0, 5) };
            stack.Children.Add(durationBox);

            var saveBtn = new Button { Content = "Сохранить", Margin = new Thickness(0, 10, 0, 0), Height = 35 };
            saveBtn.Click += (s, args) =>
            {
                service.Name = nameBox.Text;
                service.Price = decimal.Parse(priceBox.Text);
                service.DurationMinutes = int.Parse(durationBox.Text);
                Core.Context.SaveChanges();
                LoadServices();
                dialog.Close();
                MessageBox.Show("Услуга обновлена", "Успех", MessageBoxButton.OK);
            };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;
            dialog.ShowDialog();
        }

        private void DeleteService_Click(object sender, RoutedEventArgs e)
        {
            var service = ServicesGrid.SelectedItem as Services;
            if (service == null)
            {
                MessageBox.Show("Выберите услугу", "Информация", MessageBoxButton.OK);
                return;
            }

            if (MessageBox.Show($"Удалить услугу '{service.Name}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Core.Context.Services.Remove(service);
                Core.Context.SaveChanges();
                LoadServices();
                MessageBox.Show("Услуга удалена", "Успех", MessageBoxButton.OK);
            }
        }
        #endregion

        #region События
        private void MasterFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAppointments();
        }

        private void DateFilter_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAppointments();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAppointments();
        }
        #endregion
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}