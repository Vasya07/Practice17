using System;
using System.Linq;
using System.Windows;

namespace CosmicLodge.Views
{
    public partial class AppointmentDetailForMasterWindow : Window
    {
        private Appointments _appointment;
        private Action _onCompleted;

        public AppointmentDetailForMasterWindow(Appointments appointment, Action onCompleted)
        {
            InitializeComponent();
            _appointment = appointment;
            _onCompleted = onCompleted;
            LoadData();

            if (appointment.Status != 1)
            {
                CompleteBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadData()
        {
            var client = Core.Context.Users.FirstOrDefault(u => u.Id == _appointment.ClientId);
            var service = Core.Context.Services.FirstOrDefault(s => s.Id == _appointment.ServiceId);

            ClientNameText.Text = client?.FullName ?? "Неизвестен";
            ClientPhoneText.Text = client?.Phone ?? "Не указан";
            ServiceText.Text = service?.Name ?? "Неизвестна";
            DateTimeText.Text = _appointment.AppointmentDateTime.ToString("dd.MM.yyyy HH:mm");
            CommentText.Text = string.IsNullOrEmpty(_appointment.Comment) ? "Нет комментария" : _appointment.Comment;
        }

        private void Complete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show($"Отметить запись как выполненную?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _appointment.Status = 2;
                Core.Context.SaveChanges();
                _onCompleted?.Invoke();
                MessageBox.Show("Запись отмечена как выполненная", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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