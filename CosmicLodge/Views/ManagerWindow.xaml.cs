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
        }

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