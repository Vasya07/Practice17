using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using CosmicLodge.Helpers;

namespace CosmicLodge.Views
{
    public partial class ProductDetailWindow : Window
    {
        private Products _product;

        public ProductDetailWindow(Products product)
        {
            InitializeComponent();
            _product = product;
            LoadProductData();
        }

        private void LoadProductData()
        {
            NameText.Text = _product.Name;
            RatingText.Text = _product.Rating.ToString();
            ManufacturerText.Text = _product.Manufacturers?.Name ?? "Не указан";
            ProductTypeText.Text = _product.ProductTypes?.Name ?? "Не указан";
            DescriptionText.Text = _product.Description ?? "Нет описания";

            decimal finalPrice = _product.Price * (1 - _product.Discount / 100);
            FinalPriceText.Text = finalPrice.ToString("C");

            if (_product.Discount > 0)
            {
                OldPriceText.Text = _product.Price.ToString("C");
                OldPriceText.Visibility = Visibility.Visible;
                DiscountText.Text = $"-{_product.Discount}%";
                DiscountText.Visibility = Visibility.Visible;
            }
            else
            {
                OldPriceText.Visibility = Visibility.Collapsed;
                DiscountText.Visibility = Visibility.Collapsed;
            }

            if (_product.StockQuantity > 0)
            {
                StockText.Text = _product.StockQuantity.ToString();
                StockText.Foreground = Brushes.Green;
            }
            else
            {
                StockText.Text = "Нет в наличии";
                StockText.Foreground = Brushes.Red;
            }
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (!SessionManager.IsAuthenticated)
            {
                MessageBox.Show("Войдите в аккаунт", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var cartItem = Core.Context.CartItems
                    .FirstOrDefault(c => c.UserId == SessionManager.CurrentUser.Id && c.ProductId == _product.Id);

                if (cartItem != null)
                {
                    cartItem.Quantity++;
                }
                else
                {
                    cartItem = new CartItems
                    {
                        UserId = SessionManager.CurrentUser.Id,
                        ProductId = _product.Id,
                        Quantity = 1,
                        AddedAt = DateTime.Now
                    };
                    Core.Context.CartItems.Add(cartItem);
                }

                Core.Context.SaveChanges();
                MessageBox.Show($"Товар '{_product.Name}' добавлен в корзину", "Успех");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}