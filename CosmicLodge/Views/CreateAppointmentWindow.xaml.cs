using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CosmicLodge.Views
{
    public partial class CreateAppointmentWindow : Window
    {
        private List<Users> _allClients;
        private List<Services> _allServices;
        private List<Users> _allMasters;
        private DateTime? _selectedTime;
        private Services _selectedService;
        private Users _selectedMaster;
        private Users _selectedClient;

        public CreateAppointmentWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _allClients = Core.Context.Users.Where(u => u.Role == 1 && !u.IsFrozen).ToList();
            ClientCombo.ItemsSource = _allClients;
            ClientSearchBox.Text = "";

            _allServices = Core.Context.Services.Where(s => s.IsActive).ToList();
            ServiceCombo.ItemsSource = _allServices;

            DatePicker.SelectedDate = DateTime.Today;
        }

        private void ClientSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = ClientSearchBox.Text.ToLower();
            var filtered = _allClients.Where(c => c.FullName.ToLower().Contains(searchText) || c.Phone.Contains(searchText)).ToList();
            ClientCombo.ItemsSource = filtered;
        }

        private void ClientCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedClient = ClientCombo.SelectedItem as Users;
        }

        private void ServiceCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedService = ServiceCombo.SelectedItem as Services;
            UpdateMasters();
            LoadAvailableTimeSlots();
        }

        private void UpdateMasters()
        {
            if (_selectedService == null)
            {
                MasterCombo.ItemsSource = null;
                return;
            }

            var masterIds = Core.Context.MasterServices
                .Where(ms => ms.ServiceId == _selectedService.Id)
                .Select(ms => ms.MasterId)
                .ToList();

            _allMasters = Core.Context.Users.Where(u => u.Role == 2 && !u.IsFrozen && masterIds.Contains(u.Id)).ToList();
            MasterCombo.ItemsSource = _allMasters;
        }

        private void MasterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedMaster = MasterCombo.SelectedItem as Users;
            LoadAvailableTimeSlots();
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAvailableTimeSlots();
        }

        private void LoadAvailableTimeSlots()
        {
            if (_selectedMaster == null || _selectedService == null || !DatePicker.SelectedDate.HasValue)
            {
                TimeListBox.ItemsSource = null;
                return;
            }

            var workingHours = new[] { 9, 10, 11, 12, 13, 14, 15, 16, 17 };
            var selectedDate = DatePicker.SelectedDate.Value.Date;
            var startDate = selectedDate;
            var endDate = startDate.AddDays(1);

            var bookedHours = Core.Context.Appointments
                .Where(a => a.MasterId == _selectedMaster.Id
                    && a.Status == 1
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
                    var slotTime = selectedDate.AddHours(hour);
                    if (slotTime > now)
                    {
                        slots.Add(slotTime);
                    }
                }
            }

            TimeListBox.ItemsSource = slots;
        }

        private void TimeListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedTime = TimeListBox.SelectedItem as DateTime?;
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedClient == null)
            {
                MessageBox.Show("Выберите клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedService == null)
            {
                MessageBox.Show("Выберите услугу", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedMaster == null)
            {
                MessageBox.Show("Выберите мастера", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!_selectedTime.HasValue)
            {
                MessageBox.Show("Выберите время", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var appointment = new Appointments
                {
                    ClientId = _selectedClient.Id,
                    MasterId = _selectedMaster.Id,
                    ServiceId = _selectedService.Id,
                    AppointmentDateTime = _selectedTime.Value,
                    Status = 1,
                    PaymentMethod = 1,
                    Comment = CommentBox.Text,
                    CreatedAt = DateTime.Now
                };

                Core.Context.Appointments.Add(appointment);
                Core.Context.SaveChanges();

                MessageBox.Show($"Запись создана!\nКлиент: {_selectedClient.FullName}\nУслуга: {_selectedService.Name}\nМастер: {_selectedMaster.FullName}\nДата: {_selectedTime.Value:dd.MM.yyyy HH:mm}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}