using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CosmicLodge.Views
{
    public partial class EditAppointmentWindow : Window
    {
        private Appointments _appointment;
        private List<Services> _allServices;
        private List<Users> _allMasters;
        private DateTime? _selectedTime;

        public bool IsSaved { get; private set; }

        public EditAppointmentWindow(Appointments appointment)
        {
            InitializeComponent();
            _appointment = appointment;
            LoadData();
        }

        private void LoadData()
        {
            var client = Core.Context.Users.FirstOrDefault(u => u.Id == _appointment.ClientId);
            ClientText.Text = client?.FullName ?? "Неизвестен";
            _allServices = Core.Context.Services.Where(s => s.IsActive).ToList();
            ServiceCombo.ItemsSource = _allServices;
            ServiceCombo.SelectedItem = _allServices.FirstOrDefault(s => s.Id == _appointment.ServiceId);
            UpdateMasters();
            DatePicker.SelectedDate = _appointment.AppointmentDateTime.Date;

            switch (_appointment.Status)
            {
                case 1:
                    StatusCombo.SelectedIndex = 0;
                    break;
                case 2:
                    StatusCombo.SelectedIndex = 1;
                    break;
                case 3:
                    StatusCombo.SelectedIndex = 2;
                    break;
            }

            LoadAvailableTimeSlots();

            var currentTime = _appointment.AppointmentDateTime;
            _selectedTime = currentTime;
            if (TimeListBox.ItemsSource is List<DateTime> slots)
            {
                TimeListBox.SelectedItem = slots.FirstOrDefault(s => s.Hour == currentTime.Hour);
            }
        }

        private void UpdateMasters()
        {
            var selectedService = ServiceCombo.SelectedItem as Services;
            if (selectedService == null)
            {
                MasterCombo.ItemsSource = null;
                return;
            }

            var masterIds = Core.Context.MasterServices
                .Where(ms => ms.ServiceId == selectedService.Id)
                .Select(ms => ms.MasterId)
                .ToList();

            _allMasters = Core.Context.Users
                .Where(u => u.Role == 2 && !u.IsFrozen && masterIds.Contains(u.Id))
                .ToList();

            MasterCombo.ItemsSource = _allMasters;
            MasterCombo.SelectedItem = _allMasters.FirstOrDefault(m => m.Id == _appointment.MasterId);
        }

        private void ServiceCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateMasters();
            LoadAvailableTimeSlots();
        }

        private void MasterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAvailableTimeSlots();
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAvailableTimeSlots();
        }

        private void LoadAvailableTimeSlots()
        {
            var selectedMaster = MasterCombo.SelectedItem as Users;
            var selectedService = ServiceCombo.SelectedItem as Services;

            if (selectedMaster == null || selectedService == null || !DatePicker.SelectedDate.HasValue)
            {
                TimeListBox.ItemsSource = null;
                return;
            }

            var workingHours = new[] { 9, 10, 11, 12, 13, 14, 15, 16, 17 };
            var selectedDate = DatePicker.SelectedDate.Value.Date;
            var startDate = selectedDate;
            var endDate = startDate.AddDays(1);

            var bookedHours = Core.Context.Appointments
                .Where(a => a.MasterId == selectedMaster.Id
                    && a.Id != _appointment.Id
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
                    if (slotTime > now || slotTime.Date > now.Date)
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

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var selectedService = ServiceCombo.SelectedItem as Services;
            var selectedMaster = MasterCombo.SelectedItem as Users;

            if (selectedService == null)
            {
                MessageBox.Show("Выберите услугу", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedMaster == null)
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
                _appointment.ServiceId = selectedService.Id;
                _appointment.MasterId = selectedMaster.Id;
                _appointment.AppointmentDateTime = _selectedTime.Value;
                _appointment.Status = StatusCombo.SelectedIndex + 1;

                Core.Context.SaveChanges();

                MessageBox.Show("Запись успешно обновлена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                IsSaved = true;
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
            IsSaved = false;
            DialogResult = false;
            Close();
        }
    }
}