using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CosmicLodge.Helpers;

namespace CosmicLodge.Views
{
    public partial class MainWindow : Window
    {
        private List<Services> _services;
        private List<Users> _allMasters;
        private Services _selectedService;
        private Users _selectedMaster;
        private DateTime _selectedDate = DateTime.Today;
        private DateTime? _selectedTime;

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
            DatePicker.SelectedDate = DateTime.Today;
            UpdateButtonsVisibility();
        }

        private void LoadData()
        {
            _services = Core.Context.Services.Where(s => s.IsActive).ToList();
            ServicesList.ItemsSource = _services;
            ServicesList.DisplayMemberPath = "Name";

            _allMasters = Core.Context.Users.Where(u => u.Role == 2 && !u.IsFrozen).ToList(); // Role 2 = Master
        }

        private void ServicesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedService = ServicesList.SelectedItem as Services;
            UpdateMastersForService();
            UpdateButtonState();
        }

        private void UpdateMastersForService()
        {
            if (_selectedService == null)
            {
                MastersList.ItemsSource = null;
                return;
            }

            var masterIds = Core.Context.MasterServices
                .Where(ms => ms.ServiceId == _selectedService.Id)
                .Select(ms => ms.MasterId)
                .ToList();

            var availableMasters = _allMasters.Where(m => masterIds.Contains(m.Id)).ToList();
            MastersList.ItemsSource = availableMasters;
            MastersList.DisplayMemberPath = "FullName";
            _selectedMaster = null;
            _selectedTime = null;
            TimeSlotsList.ItemsSource = null;
        }

        private void MastersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedMaster = MastersList.SelectedItem as Users;
            _selectedTime = null;
            LoadAvailableTimeSlots();
            UpdateButtonState();
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DatePicker.SelectedDate.HasValue)
            {
                _selectedDate = DatePicker.SelectedDate.Value;
                _selectedTime = null;
                LoadAvailableTimeSlots();
                UpdateButtonState();
            }
        }

        private void LoadAvailableTimeSlots()
        {
            if (_selectedMaster == null || _selectedService == null)
            {
                TimeSlotsList.ItemsSource = null;
                return;
            }

            var workingHours = new[] { 9, 10, 11, 12, 13, 14, 15, 16, 17 };
            var startDate = _selectedDate.Date;
            var endDate = startDate.AddDays(1);

            var bookedHours = Core.Context.Appointments
                .Where(a => a.MasterId == _selectedMaster.Id
                    && a.Status == 1  // 1 = Scheduled
                    && a.AppointmentDateTime >= startDate
                    && a.AppointmentDateTime < endDate)
                .Select(a => a.AppointmentDateTime.Hour)
                .ToList();

            var slots = new List<DateTime>();
            var now = DateTime.Now;

            foreach (var hour in workingHours)
            {
                if (!bookedHours.Contains(hour))
                {
                    var slotTime = _selectedDate.Date.AddHours(hour);
                    if (slotTime > now)
                    {
                        slots.Add(slotTime);
                    }
                }
            }

            TimeSlotsList.ItemsSource = slots;
        }

        private void TimeSlotsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedTime = TimeSlotsList.SelectedItem as DateTime?;
            UpdateButtonState();
        }

        private void UpdateButtonState()
        {
            MakeAppointmentBtn.IsEnabled = _selectedService != null
                && _selectedMaster != null
                && _selectedTime.HasValue;
        }

        private void MakeAppointmentBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!SessionManager.IsAuthenticated)
            {
                MessageBox.Show("Войдите в аккаунт для записи", "Требуется авторизация",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!_selectedTime.HasValue)
            {
                MessageBox.Show("Выберите время записи", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var detailWindow = new AppointmentDetailWindow(_selectedService, _selectedMaster, _selectedTime.Value);
            if (detailWindow.ShowDialog() == true && detailWindow.IsConfirmed)
            {
                try
                {
                    var appointment = new Appointments
                    {
                        ClientId = SessionManager.CurrentUser.Id,
                        MasterId = _selectedMaster.Id,
                        ServiceId = _selectedService.Id,
                        AppointmentDateTime = _selectedTime.Value,
                        Status = 1,
                        PaymentMethod = detailWindow.PaymentMethod,
                        Comment = detailWindow.Comment,
                        CreatedAt = DateTime.Now
                    };

                    Core.Context.Appointments.Add(appointment);
                    Core.Context.SaveChanges();

                    MessageBox.Show($"Запись подтверждена!\n{_selectedTime.Value:dd.MM.yyyy HH:mm}",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    LoadAvailableTimeSlots();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ProductsBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new ProductsWindow();
            window.ShowDialog();
        }

        private void CartBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!SessionManager.IsAuthenticated)
            {
                MessageBox.Show("Войдите в аккаунт", "Требуется авторизация",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var window = new CartWindow();
            window.ShowDialog();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new LoginWindow();
            window.ShowDialog();
            UpdateButtonsVisibility();
            LoadAvailableTimeSlots();
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Выйти из аккаунта?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                SessionManager.Logout();
                UpdateButtonsVisibility();

                _selectedService = null;
                _selectedMaster = null;
                _selectedTime = null;
                ServicesList.SelectedItem = null;
                MastersList.SelectedItem = null;
                TimeSlotsList.ItemsSource = null;
                UpdateButtonState();

                MessageBox.Show("Вы вышли из аккаунта", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AccountBtn_Click(object sender, RoutedEventArgs e)
        {
            var role = SessionManager.CurrentUser?.Role ?? 0;

            if (role == 1) // Client
            {
                var window = new AccountWindow();
                window.ShowDialog();
            }
            else if (role == 2) // Master
            {
                var window = new MasterWindow();
                window.ShowDialog();
            }
            else if (role == 3) // Manager
            {
                var window = new ManagerWindow();
                window.ShowDialog();
            }
            else if (role == 4) // Administrator
            {
                var window = new AdminWindow();
                window.ShowDialog();
            }
            UpdateButtonsVisibility();
        }

        private void UpdateButtonsVisibility()
        {
            if (SessionManager.IsAuthenticated)
            {
                LoginBtn.Visibility = Visibility.Collapsed;
                AccountBtn.Visibility = Visibility.Visible;
                LogoutBtn.Visibility = Visibility.Visible;
            }
            else
            {
                LoginBtn.Visibility = Visibility.Visible;
                AccountBtn.Visibility = Visibility.Collapsed;
                LogoutBtn.Visibility = Visibility.Collapsed;
            }
        }
    }
}