using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Entity.Migrations;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using WSUniversalLib;

namespace UP._01._01.A.pages
{
    /// <summary>
    /// Логика взаимодействия для EditNewProductPage.xaml
    /// </summary>
    public partial class EditNewProductPage : Page, INotifyPropertyChanged
    {
        private Product _product;
        public Product Product
        {
            get { return _product; }
            set
            {
                _product = value;
                OnPropertyChanged(nameof(Product));
            }
        }

        private Product origProduct;

        public ObservableCollection<ProductCategory> productsCategories { get; } = new ObservableCollection<ProductCategory>();
        public List<Suplier> Supliers { get; set; }
        public List<Manufactures> Manufacturees { get; set; }
        private bool isNew = true;
        private string pathDirectory;

        private BitmapImage _coverPaht;
        public BitmapImage CoverPath
        {
            get => _coverPaht;
            set
            {
                _coverPaht = value;
                OnPropertyChanged(nameof(CoverPath));
            }
        }
        public EditNewProductPage(Product product = null)
        {
            isNew = product == null;
            if (product == null) product = new Product();
            origProduct = Clone(product);
            this.Product = product ?? new Product();


            Supliers = Core.context.Suplier.ToList();
            Manufacturees = Core.context.Manufactures.ToList();

            InitializeComponent();
            DataContext = this;

            btnDelete.Visibility = isNew ? Visibility.Collapsed : Visibility.Visible;

            pathDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.FullName;
            pathDirectory = $"{pathDirectory}\\images";
            CoverPath = Product.CoverPathImg;

            var categories = Core.context.ProductCategory;

            productsCategories.Clear();
            foreach (ProductCategory category in categories)
            {
                productsCategories.Add(category);
            }

        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text[0]);
        }
        private void NavigateBack()
        {
            NavigationService.GoBack();
        }


        private void SaveImg()
        {
            //var filePath = Product.CoverPath;
            string targetDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

            Directory.CreateDirectory(targetDir);



            string destPath = Path.Combine(targetDir, Product.CoverPath);


            if (!isNew && !string.Equals(origProduct.CoverPath, "picture.png"))
            {
                string oldImgPath = Path.Combine(targetDir, origProduct.CoverPath);
                if (File.Exists(oldImgPath) && !File.Equals(destPath, oldImgPath))
                {
                    File.Delete(oldImgPath);
                }

            }

            File.Copy(CoverPath.UriSource.LocalPath, destPath, true);
        }

        private void BtnChangeImage_Click(object sender, RoutedEventArgs e)
        {
            Console.WriteLine(Product.CoverPathImg);
            var res = new OpenFileDialog();
            res.Filter = "(*.jpg;*.png)|*.jpg;*.png";


            if (res.ShowDialog() == true)
            {
                var filePath = res.FileName;
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(filePath);
                bitmap.EndInit();
                bitmap.Freeze();
                CoverPath = bitmap;

                Product.CoverPath = Path.GetFileName(filePath);
                OnPropertyChanged(nameof(Product));
            }

        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var result = MBHelperLibrary.MBHelperLibrary.MessQuestion("Вы действительно хотите удалить продукт?");
            if (result)
            {
                if (Core.context.OrderProducts.Any(d => d.ProductID == Product.ID))
                {
                    MBHelperLibrary.MBHelperLibrary.MessError("Продукт не удален");
                    return;
                }
                //Product.IsActive = false;
                try
                {
                    Core.context.Product.Remove(Product);
                    Core.context.SaveChanges();
                }
                catch (Exception)
                {
                    MBHelperLibrary.MBHelperLibrary.MessError("ER:Продукт не удален");

                    return;
                }
                MBHelperLibrary.MBHelperLibrary.MessInformation("Продукт успешно удален");
                NavigateBack();

            }

        }

        private bool CheckField()
        {
            if (string.IsNullOrWhiteSpace(Product.Name) ||
                string.IsNullOrWhiteSpace(Product.Description) ||
                string.IsNullOrWhiteSpace(Product.UnitMeasurement_) ||
                Product.ProductCategory == null ||
                Product.Suplier == null ||
                Product.Manufactures == null || 
                Product.Price == 0)
                return false;
            return true;
        }

        private void BtnSaveOrCreate_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckField())
            {
                MBHelperLibrary.MBHelperLibrary.MessWarning("Есть незаполненные поля");
                return;
            }
            try
            {
                if (isNew)
                    Core.context.Product.Add(Product);
                Core.context.SaveChanges();
                if (Product.CoverPath != origProduct.CoverPath)
                    SaveImg();
            }
            catch (Exception ex)
            {
                MBHelperLibrary.MBHelperLibrary.MessError($"Error: {ex}");
                return;
            }
            MBHelperLibrary.MBHelperLibrary.MessInformation(!isNew ? "Все изменения успешно сохранены" : "Продукт успешно создан");
            NavigateBack();

        }

        private void Window_Error(object sender, ValidationErrorEventArgs e)
        {
            if (e.Action == ValidationErrorEventAction.Added)
            {
                txtPrice.Text = Product.Price.ToString().Replace(',', '.');
                MBHelperLibrary.MBHelperLibrary.MessError("Неверный формат");
            }
        }
        public Product Clone(Product product)
        {
            var origProd = new Product
            {
                Name = product.Name,
                UnitMeasurement_ = product.UnitMeasurement_,
                Price = product.Price,
                SuplierID = product.SuplierID,
                ManufactureID = product.ManufactureID,
                CategoryID = product.CategoryID,
                Discount = product.Discount,
                QuantityStocke = product.QuantityStocke,
                Description = product.Description,
                CoverPath = product.CoverPath
            };
            return origProd;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {


            //if (MBHelperLibrary.MBHelperLibrary.MessQuestion("Есть несохраненные изменения.\n\nВы действительно хотите выйти?"))

            Product.CoverPath = origProduct.CoverPath;
            Product.Name = origProduct.Name;
            Product.UnitMeasurement_ = origProduct.UnitMeasurement_;
            Product.Price = origProduct.Price;
            Product.SuplierID = origProduct.SuplierID;
            Product.ManufactureID = origProduct.ManufactureID;
            Product.CategoryID = origProduct.CategoryID;
            Product.Discount = origProduct.Discount;
            Product.QuantityStocke = origProduct.QuantityStocke;
            Product.Description = origProduct.Description;
            Product.CoverPath = origProduct.CoverPath;
            NavigateBack();
            return;
            //}

            //this.Close();
        }

        private void BtnCalculateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtOrderCount.Text, out int orderCount) || orderCount <= 0)
            {
                MBHelperLibrary.MBHelperLibrary.MessError("Введите корректное целое количество товара для заказа.");
                return;
            }

            if (Product.ProductCategory == null || Product.Suplier == null)
            {
                MBHelperLibrary.MBHelperLibrary.MessInformation("Выберите категорию и поставщика товара.");

                return;
            }

            int categoryId = Product.ProductCategory.ID;
            int supplierId = Product.Suplier.ID; 
            float price = (float)Product.Price;
            float discount = (float)Product.Discount;

            Calculation calc = new Calculation();
            int result = calc.GetQuantityForOrder(categoryId, supplierId, orderCount, price, discount);

            if (result == -1)
            {
                txtCalculationResult.Text = "Ошибка расчета (-1)";
                MessageBox.Show("Некорректные данные для расчета (проверьте цену, скидку, ID категории или поставщика).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                txtCalculationResult.Text = $"К закупке: {result}";
            }
        }
    }

}
