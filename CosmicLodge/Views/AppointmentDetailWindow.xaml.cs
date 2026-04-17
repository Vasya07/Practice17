using System;
using System.Windows;

namespace CosmicLodge.Views
{
    public partial class AppointmentDetailWindow : Window
    {
        private Services _service;
        private Users _master;
        private DateTime _dateTime;

        public bool IsConfirmed { get; private set; }
        public int PaymentMethod { get; private set; }
        public string Comment { get; private set; }

        public AppointmentDetailWindow(Services service, Users master, DateTime dateTime)
        {
            InitializeComponent();
            _service = service;
            _master = master;
            _dateTime = dateTime;

            ServiceText.Text = service.Name;
            MasterText.Text = master.FullName;
            DateTimeText.Text = dateTime.ToString("dd.MM.yyyy HH:mm");
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            IsConfirmed = true;
            PaymentMethod = PaymentCombo.SelectedIndex + 1;
            Comment = CommentBox.Text;
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            IsConfirmed = false;
            DialogResult = false;
            Close();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}