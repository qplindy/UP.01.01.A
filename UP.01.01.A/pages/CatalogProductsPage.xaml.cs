using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UP._01._01.A.pages
{
    /// <summary>
    /// Логика взаимодействия для CatalogProductsPage.xaml
    /// </summary>
    public partial class CatalogProductsPage : Page, INotifyPropertyChanged
    {
        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();
        public List<string> SortingLst { get; set; }
        public List<string> FiltringLst { get; set; }
        private List<Product> _allProducts;

        private string txtSearch = "";
        public string TxtSearch
        {
            get
            {
                return txtSearch;
            }
            set
            {
                txtSearch = value;
                Sorting();
                OnPropertyChanged(nameof(TxtSearch));
            }
        }
        private string sortText = "Все";
        public string SortText
        {
            get
            {
                return sortText;
            }
            set
            {
                sortText = value;
                Sorting();
                OnPropertyChanged(nameof(SortText));
            }
        }
        private string filtText = "Все поставщики";
        public string FiltText
        {
            get
            {
                return filtText;
            }
            set
            {
                filtText = value;
                Sorting();
                OnPropertyChanged(nameof(FiltText));
            }
        }
        public CatalogProductsPage()
        {
            DataContext = this;
            InitializeComponent();

            SortingLst = new List<string> {
                "Все",
                "По возрастанию количества на складе",
                "По убыванию количества на складе",
            };
            comboSort.ItemsSource = SortingLst;

            FiltringLst = Core.context.Suplier.Select(x => x.Name).ToList();
            FiltringLst.Insert(0, "Все поставщики");
            comboFilt.ItemsSource = FiltringLst;

        }


        public void Sorting()
        {
            var searchTxt = TxtSearch.ToLower();
            var lstProduct = _allProducts.Where(p =>
            p.Name.ToLower().Contains(searchTxt) ||
            p.Description.ToLower().Contains(searchTxt) ||
            p.Suplier.Name.ToLower().Contains(searchTxt) ||
            p.Manufactures.Name.ToLower().Contains(searchTxt) ||
            p.UnitMeasurement_.ToLower().Contains(searchTxt) ||
            p.ProductCategory.Name.ToLower().Contains(searchTxt)
            );
            switch (SortText)
            {
                case "По возрастанию количества на складе":
                    lstProduct = lstProduct.OrderBy(p => p.QuantityStocke);
                    break;
                case "По убыванию количества на складе":
                    lstProduct = lstProduct.OrderByDescending(p => p.QuantityStocke);

                    break;
                case "По возрастанию цены":
                    lstProduct = lstProduct.OrderBy(p => p.totalPrice);

                    break;
                case "По убыванию цены":
                    lstProduct = lstProduct.OrderByDescending(p => p.totalPrice);

                    break;
                case "По возрастанию скидки":
                    lstProduct = lstProduct.OrderBy(p => p.Discount);

                    break;
                case "По убыванию скидки":
                    lstProduct = lstProduct.OrderByDescending(p => p.Discount);

                    break;
            }

            if (FiltText != "Все поставщики")
            {
                lstProduct = lstProduct.Where(p => p.Suplier.Name == FiltText);
            }


            Products.Clear();

            foreach (Product product in lstProduct)
            {
                Products.Add(product);
            }

        }


        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void RefreshData()
        {
            _allProducts = Core.context.Product.ToList();

            Products.Clear();
            foreach (Product product in _allProducts)
            {
                Products.Add(product);
            }
            Sorting();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            btnOrder.Visibility = UserData.IsAuth && UserData.User.RoleID != 3 ? Visibility.Visible : Visibility.Collapsed;
            RefreshData();

            //btnBack.Visibility =  UserData.IsAuth ? Visibility.Collapsed : Visibility.Visible;
            btnCreateProuduct.Visibility = UserData.User?.IsAdmin ?? false ? Visibility.Visible : Visibility.Collapsed;
            stckPanelPoisk.Visibility = (UserData.IsAuth && UserData.User?.RoleID != 3) ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!UserData.User?.IsAdmin ?? true) return;
            Product product = (sender as ListBox).SelectedItem as Product;
            var page = new EditNewProductPage(product);
            NavigationService.Navigate(page);

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            UserData.User = null;

            NavigationService.GoBack();
        }

        private void btnCreateProuduct_Click(object sender, RoutedEventArgs e)
        {
            var page = new EditNewProductPage();
            NavigationService.Navigate(page);
        }
        private void btnOrder_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage());
        }
    }

}
