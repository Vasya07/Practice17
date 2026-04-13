using CosmicLodge.Helpers;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CosmicLodge.Views
{
    public partial class CartWindow : Window
    {
        private ObservableCollection<CartItemViewModel> _cartItems;

        public class CartItemViewModel
        {
            public CartItems CartItem { get; set; }
            public Products Product { get; set; }
            public int Quantity { get; set; }
            public decimal TotalPrice => (Product.Price * (1 - Product.Discount / 100) * Quantity);
        }

        public CartWindow()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            var items = Core.Context.CartItems
                .Where(c => c.UserId == SessionManager.CurrentUser.Id)
                .ToList()
                .Select(c => new CartItemViewModel
                {
                    CartItem = c,
                    Product = c.Products,
                    Quantity = c.Quantity
                })
                .ToList();

            _cartItems = new ObservableCollection<CartItemViewModel>(items);
            CartItemsControl.ItemsSource = _cartItems;
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            var total = _cartItems.Sum(i => i.TotalPrice);
            TotalText.Text = total.ToString("C");
        }

        private void Increase_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as CartItemViewModel;
            if (item != null)
            {
                item.Quantity++;
                item.CartItem.Quantity = item.Quantity;
                Core.Context.SaveChanges();
                UpdateTotal();
                CartItemsControl.Items.Refresh();
            }
        }

        private void Decrease_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as CartItemViewModel;
            if (item != null && item.Quantity > 1)
            {
                item.Quantity--;
                item.CartItem.Quantity = item.Quantity;
                Core.Context.SaveChanges();
                UpdateTotal();
                CartItemsControl.Items.Refresh();
            }
            else if (item != null && item.Quantity == 1)
            {
                RemoveFromCart(item);
            }
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as CartItemViewModel;
            if (item != null)
            {
                RemoveFromCart(item);
            }
        }

        private void RemoveFromCart(CartItemViewModel item)
        {
            Core.Context.CartItems.Remove(item.CartItem);
            Core.Context.SaveChanges();
            _cartItems.Remove(item);
            UpdateTotal();
        }

        private void ClearCart_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Очистить всю корзину?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                foreach (var item in _cartItems.ToList())
                {
                    Core.Context.CartItems.Remove(item.CartItem);
                }
                Core.Context.SaveChanges();
                _cartItems.Clear();
                UpdateTotal();
            }
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (!_cartItems.Any())
            {
                MessageBox.Show("Корзина пуста", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var order = new Orders
                {
                    UserId = SessionManager.CurrentUser.Id,
                    OrderDate = DateTime.Now,
                    DeliveryDate = DateTime.Now.AddDays(3),
                    PaymentMethod = 2, // Card
                    Status = "Новый",
                    TotalAmount = _cartItems.Sum(i => i.TotalPrice)
                };

                Core.Context.Orders.Add(order);
                Core.Context.SaveChanges();

                foreach (var item in _cartItems)
                {
                    var orderItem = new OrderItems
                    {
                        OrderId = order.Id,
                        ProductId = item.Product.Id,
                        Quantity = item.Quantity,
                        PriceAtPurchase = item.Product.Price * (1 - item.Product.Discount / 100)
                    };
                    Core.Context.OrderItems.Add(orderItem);
                    Core.Context.CartItems.Remove(item.CartItem);
                }

                Core.Context.SaveChanges();

                MessageBox.Show($"Заказ #{order.Id} оформлен!\nСумма: {order.TotalAmount:C}\nДоставка: {order.DeliveryDate:dd.MM.yyyy}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}