using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CosmicLodge.Helpers;

namespace CosmicLodge.Views
{
    public partial class ProductsWindow : Window
    {
        private List<Products> _allProducts;

        public ProductsWindow()
        {
            InitializeComponent();
            LoadData();
            ProductsControl.ItemContainerGenerator.StatusChanged += ItemContainerGenerator_StatusChanged;
        }

        private void LoadData()
        {
            _allProducts = Core.Context.Products.ToList();

            var types = Core.Context.ProductTypes.ToList();
            types.Insert(0, new ProductTypes { Id = 0, Name = "Все" });
            TypeFilter.ItemsSource = types;
            TypeFilter.DisplayMemberPath = "Name";
            TypeFilter.SelectedIndex = 0;

            var manufacturers = Core.Context.Manufacturers.ToList();
            manufacturers.Insert(0, new Manufacturers { Id = 0, Name = "Все" });
            ManufacturerFilter.ItemsSource = manufacturers;
            ManufacturerFilter.DisplayMemberPath = "Name";
            ManufacturerFilter.SelectedIndex = 0;

            RefreshProducts();
        }

        private void ItemContainerGenerator_StatusChanged(object sender, EventArgs e)
        {
            if (ProductsControl.ItemContainerGenerator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
            {
                UpdateAllProductCards();
            }
        }

        private void UpdateAllProductCards()
        {
            if (ProductsControl == null || ProductsControl.Items == null) return;

            for (int i = 0; i < ProductsControl.Items.Count; i++)
            {
                var item = ProductsControl.Items[i];
                var container = ProductsControl.ItemContainerGenerator.ContainerFromItem(item) as ContentPresenter;

                if (container != null)
                {
                    UpdateSingleProductCard(container, item as Products);
                }
            }
        }

        private void UpdateSingleProductCard(ContentPresenter container, Products product)
        {
            if (product == null) return;

            var border = FindVisualChild<Border>(container, "ProductBorder");
            if (border != null)
            {
                if (product.Discount > 15)
                {
                    border.Background = new SolidColorBrush(Color.FromRgb(220, 255, 220));
                }
                else if (product.StockQuantity <= 0)
                {
                    border.Background = new SolidColorBrush(Color.FromRgb(240, 240, 240));
                }
                else
                {
                    border.Background = Brushes.White;
                }
            }

            var finalPriceText = FindVisualChild<TextBlock>(container, "FinalPriceText");
            if (finalPriceText != null)
            {
                decimal finalPrice = product.Price * (1 - product.Discount / 100);
                finalPriceText.Text = finalPrice.ToString("C");
            }

            var oldPriceText = FindVisualChild<TextBlock>(container, "OldPriceText");
            if (oldPriceText != null)
            {
                if (product.Discount > 0)
                {
                    oldPriceText.Text = product.Price.ToString("C");
                    oldPriceText.Visibility = Visibility.Visible;
                }
                else
                {
                    oldPriceText.Visibility = Visibility.Collapsed;
                }
            }

            var discountText = FindVisualChild<TextBlock>(container, "DiscountText");
            if (discountText != null)
            {
                if (product.Discount > 0)
                {
                    discountText.Text = $"-{product.Discount}%";
                    discountText.Visibility = Visibility.Visible;
                }
                else
                {
                    discountText.Visibility = Visibility.Collapsed;
                }
            }

            var stockStatusText = FindVisualChild<TextBlock>(container, "StockStatusText");
            if (stockStatusText != null)
            {
                if (product.StockQuantity > 0)
                {
                    stockStatusText.Text = $"В наличии: {product.StockQuantity} шт.";
                    stockStatusText.Foreground = Brushes.Green;
                    stockStatusText.Visibility = Visibility.Visible;
                }
                else
                {
                    stockStatusText.Text = "Нет в наличии";
                    stockStatusText.Foreground = Brushes.Red;
                    stockStatusText.Visibility = Visibility.Visible;
                }
            }

            var addToCartBtn = FindVisualChild<Button>(container, "AddToCartBtn");
            if (addToCartBtn != null)
            {
                addToCartBtn.IsEnabled = product.StockQuantity > 0;
                if (product.StockQuantity <= 0)
                {
                    addToCartBtn.Background = Brushes.Gray;
                    addToCartBtn.Cursor = System.Windows.Input.Cursors.Arrow;
                }
                else
                {
                    addToCartBtn.Background = new SolidColorBrush(Color.FromRgb(108, 99, 255));
                    addToCartBtn.Cursor = System.Windows.Input.Cursors.Hand;
                }
            }
        }

        private T FindVisualChild<T>(DependencyObject parent, string name) where T : FrameworkElement
        {
            if (parent == null) return null;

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

        private void RefreshProducts()
        {
            if (ProductsControl == null) return;

            if (_allProducts == null || !_allProducts.Any())
            {
                ProductsControl.ItemsSource = null;
                return;
            }

            var filtered = _allProducts.AsEnumerable();

            if (TypeFilter.SelectedItem is ProductTypes selectedType && selectedType.Id != 0)
            {
                filtered = filtered.Where(p => p.ProductTypeId == selectedType.Id);
            }

            if (ManufacturerFilter.SelectedItem is Manufacturers selectedManufacturer && selectedManufacturer.Id != 0)
            {
                filtered = filtered.Where(p => p.ManufacturerId == selectedManufacturer.Id);
            }

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                filtered = filtered.Where(p => p.Name.ToLower().Contains(SearchBox.Text.ToLower()));
            }

            var sortBy = (SortBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            switch (sortBy)
            {
                case "По цене (возрастание)":
                    filtered = filtered.OrderBy(p => p.Price * (1 - p.Discount / 100));
                    break;
                case "По цене (убывание)":
                    filtered = filtered.OrderByDescending(p => p.Price * (1 - p.Discount / 100));
                    break;
                case "По рейтингу":
                    filtered = filtered.OrderByDescending(p => p.Rating);
                    break;
                case "По скидке":
                    filtered = filtered.OrderByDescending(p => p.Discount);
                    break;
                default:
                    filtered = filtered.OrderBy(p => p.Name);
                    break;
            }

            ProductsControl.ItemsSource = filtered.ToList();
            UpdateAllProductCards();
        }

        private void TypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshProducts();
        }

        private void ManufacturerFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshProducts();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshProducts();
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshProducts();
        }

        private void ProductBorder_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                var border = sender as Border;
                var product = border?.DataContext as Products;
                if (product != null)
                {
                    var detailWindow = new ProductDetailWindow(product);
                    detailWindow.ShowDialog();
                }
            }
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (!SessionManager.IsAuthenticated)
            {
                MessageBox.Show("Пожалуйста, войдите в аккаунт", "Требуется авторизация",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var button = sender as Button;
            var product = button?.Tag as Products;

            if (product == null) return;

            if (product.StockQuantity <= 0)
            {
                MessageBox.Show("Товар временно отсутствует в наличии", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var cartItem = Core.Context.CartItems
                    .FirstOrDefault(c => c.UserId == SessionManager.CurrentUser.Id && c.ProductId == product.Id);

                int newQuantity = (cartItem?.Quantity ?? 0) + 1;

                if (newQuantity > product.StockQuantity)
                {
                    MessageBox.Show($"Нельзя добавить больше, чем есть на складе. Доступно: {product.StockQuantity} шт.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cartItem != null)
                {
                    cartItem.Quantity++;
                }
                else
                {
                    cartItem = new CartItems
                    {
                        UserId = SessionManager.CurrentUser.Id,
                        ProductId = product.Id,
                        Quantity = 1,
                        AddedAt = DateTime.Now
                    };
                    Core.Context.CartItems.Add(cartItem);
                }

                Core.Context.SaveChanges();
                MessageBox.Show($"Товар '{product.Name}' добавлен в корзину", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public void RefreshProductsList()
        {
            RefreshProducts();
        }
    }
}