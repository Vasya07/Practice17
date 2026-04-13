using CosmicLodge.Helpers;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CosmicLodge.Views
{
    public partial class MasterWindow : Window
    {
        public MasterWindow()
        {
            InitializeComponent();
            LoadAppointments();
            LoadServices();
            AppointmentsGrid.LoadingRow += AppointmentsGrid_LoadingRow;
        }

        private void AppointmentsGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var appointment = e.Row.DataContext as Appointments;
            if (appointment != null)
            {
                var completeBtn = FindVisualChild<Button>(e.Row, "CompleteBtn");
                if (completeBtn != null)
                {
                    completeBtn.Visibility = appointment.Status == 1 ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        private T FindVisualChild<T>(DependencyObject parent, string name) where T : FrameworkElement
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T t && t.Name == name)
                    return t;

                var result = FindVisualChild<T>(child, name);
                if (result != null)
                    return result;
            }
            return null;
        }

        private void LoadAppointments()
        {
            var appointments = Core.Context.Appointments
                .Where(a => a.MasterId == SessionManager.CurrentUser.Id)
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToList();

            ApplyFilter(appointments);
        }

        private void ApplyFilter(System.Collections.Generic.List<Appointments> appointments)
        {
            var selectedFilter = (FilterCombo.SelectedItem as ComboBoxItem)?.Content.ToString();
            var now = DateTime.Now;
            var today = now.Date;

            var filtered = appointments.AsEnumerable();

            switch (selectedFilter)
            {
                case "На сегодня":
                    filtered = filtered.Where(a => a.AppointmentDateTime.Date == today);
                    break;
                case "Завершенные":
                    filtered = filtered.Where(a => a.Status == 2);
                    break;
                case "Отмененные":
                    filtered = filtered.Where(a => a.Status == 3);
                    break;
                default:
                    filtered = filtered.Where(a => a.Status == 1);
                    break;
            }

            AppointmentsGrid.ItemsSource = filtered.ToList();
        }

        private void FilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAppointments();
        }

        private void LoadServices()
        {
            var services = Core.Context.MasterServices
                .Where(ms => ms.MasterId == SessionManager.CurrentUser.Id)
                .ToList();

            ServicesGrid.ItemsSource = services;
        }

        private void CompleteAppointment_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var appointment = button?.Tag as Appointments;

            if (appointment != null && appointment.Status == 1)
            {
                if (MessageBox.Show($"Отметить запись от {appointment.AppointmentDateTime:dd.MM.yyyy HH:mm} как выполненную?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    appointment.Status = 2;
                    Core.Context.SaveChanges();
                    LoadAppointments();
                    MessageBox.Show("Запись отмечена как выполненная", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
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
    }
}