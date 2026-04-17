using System;
using System.Windows;

namespace CosmicLodge.Views
{
    public partial class DeliveryDateWindow : Window
    {
        public bool IsConfirmed { get; private set; }
        public DateTime SelectedDate { get; private set; }
        public int PaymentMethod { get; private set; }

        public DeliveryDateWindow()
        {
            InitializeComponent();

            DeliveryDatePicker.DisplayDateStart = DateTime.Today;
            DeliveryDatePicker.DisplayDateEnd = DateTime.Today.AddDays(7);
            DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(1);
        }

        private void DeliveryDatePicker_SelectedDateChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (DeliveryDatePicker.SelectedDate.HasValue)
            {
                var selectedDate = DeliveryDatePicker.SelectedDate.Value;
                var minDate = DateTime.Today;
                var maxDate = DateTime.Today.AddDays(7);

                if (selectedDate < minDate)
                {
                    WarningText.Text = "Дата доставки не может быть раньше сегодняшнего дня";
                    DeliveryDatePicker.SelectedDate = minDate;
                }
                else if (selectedDate > maxDate)
                {
                    WarningText.Text = "Дата доставки не может быть позже чем через 7 дней";
                    DeliveryDatePicker.SelectedDate = maxDate;
                }
                else
                {
                    WarningText.Text = "";
                }
            }
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (!DeliveryDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату доставки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsConfirmed = true;
            SelectedDate = DeliveryDatePicker.SelectedDate.Value;
            PaymentMethod = PaymentCombo.SelectedIndex + 1;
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
            this.Close();
        }
    }
}