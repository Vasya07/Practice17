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

            if (SessionManager.CurrentUser == null)
            {
                MessageBox.Show("Ошибка: пользователь не авторизован", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            Loaded += MasterWindow_Loaded;
        }

        private void MasterWindow_Loaded(object sender, RoutedEventArgs e)
        {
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
            try
            {
                if (SessionManager.CurrentUser == null) return;

                var appointments = Core.Context.Appointments
                    .Where(a => a.MasterId == SessionManager.CurrentUser.Id)
                    .OrderByDescending(a => a.AppointmentDateTime)
                    .ToList();

                ApplyFilter(appointments);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки записей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilter(System.Collections.Generic.List<Appointments> appointments)
        {
            try
            {
                if (AppointmentsGrid == null)
                {
                    System.Diagnostics.Debug.WriteLine("AppointmentsGrid = null!");
                    return;
                }

                if (FilterCombo == null || appointments == null) return;

                var selectedItem = FilterCombo.SelectedItem as ComboBoxItem;
                var selectedFilter = selectedItem?.Content?.ToString();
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
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}\n{ex.StackTrace}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAppointments();
        }

        private void LoadServices()
        {
            try
            {
                if (SessionManager.CurrentUser == null) return;

                var services = Core.Context.MasterServices
                    .Where(ms => ms.MasterId == SessionManager.CurrentUser.Id)
                    .ToList();

                ServicesGrid.ItemsSource = services;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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

        private void AppointmentsGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var appointment = AppointmentsGrid.SelectedItem as Appointments;
            if (appointment != null)
            {
                var detailWindow = new AppointmentDetailForMasterWindow(appointment, () => LoadAppointments());
                detailWindow.ShowDialog();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}