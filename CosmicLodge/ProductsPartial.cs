using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CosmicLodge
{
    public partial class Products
    {
        public string StockStatus
        {
            get
            {
                if (StockQuantity > 0)
                    return $"В наличии: {StockQuantity} шт.";
                else
                    return "Нет в наличии";
            }
        }

        public Brush StockStatusColor
        {
            get
            {
                if (StockQuantity > 0)
                    return Brushes.Green;
                else
                    return Brushes.Red;
            }
        }

        public BitmapImage ProductImage
        {
            get
            {
                if (string.IsNullOrEmpty(ImageUrl))
                    return GetDefaultImage();

                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(ImageUrl);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    return bitmap;
                }
                catch
                {
                    return GetDefaultImage();
                }
            }
        }

        private BitmapImage GetDefaultImage()
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri("https://via.placeholder.com/150?text=No+Image");
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            return bitmap;
        }
    }
}