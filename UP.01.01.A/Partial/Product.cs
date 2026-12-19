using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Xml.Linq;

namespace UP._01._01.A
{
    public partial class Product
    {
        public BitmapImage CoverPathImg
        {
            get
            {
                var fileName = string.IsNullOrWhiteSpace(CoverPath) ? "picture.png" : CoverPath;
                var imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", fileName);
                if (!File.Exists(imgPath))
                    return null;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(imgPath);
                bitmap.EndInit();
                bitmap.Freeze();

                return bitmap;
            }
        }

        public bool IsDiscountBig => QuantityStocke > 0 && Discount > 15;
        public bool IsOld => ID != 0;
        private bool _isActive = true;
        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
            }
        }
        public bool IsProd => QuantityStocke > 0;
        private decimal _totalPrice;

        public decimal totalPrice
        {
            get
            {
                if (IsDiscount)
                {
                    _totalPrice = Price - (Price * Discount / 100);
                }
                return _totalPrice;
            }
            set
            {
                _totalPrice = value;
            }
        }

        public string CategoryNameAndName => $"{ProductCategory?.Name}  |  {Name}";
        public bool IsDiscount => IsProd && Discount > 0;
    }

}
