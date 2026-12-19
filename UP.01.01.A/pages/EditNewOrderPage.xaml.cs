using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Migrations;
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
    /// Логика взаимодействия для EditNewOrderPage.xaml
    /// </summary>
    public partial class EditNewOrderPage : Page, INotifyPropertyChanged
    {

        private Orders _OldOrder = new Orders();
        private Orders _order;
        public Orders Order
        {
            get => _order;
            set
            {
                _order = value;
                OnPropertyChanged(nameof(Order));
            }
        }
        private bool isNew = false;
        public List<OrderStatus> orderStatuses { get; set; }
        public List<PunktVidachi> PickupPoints { get; set; }
        public EditNewOrderPage(Orders order = null)
        {
            isNew = order == null;
            order = order ?? new Orders() { DateOrder = DateTime.Now, DateDelivery = DateTime.Now.AddDays(2) };
            Order = order;

            _OldOrder.ID = order.ID;
            _OldOrder.Articl = order.Articl;
            _OldOrder.PickupPoint = order.PickupPoint;
            _OldOrder.Code = order.Code;
            _OldOrder.OrderStatus = order.OrderStatus;

            orderStatuses = Core.context.OrderStatus.ToList();

            PickupPoints = Core.context.PunktVidachi.ToList();

            InitializeComponent();
            DataContext = this;
            btnDelete.Visibility = isNew ? Visibility.Collapsed : Visibility.Visible;
        }


        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private void NavigateBack()
        {
            NavigationService.GoBack();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {

            Order.ID = _OldOrder.ID;
            Order.Articl = _OldOrder.Articl;
            Order.PickupPoint = _OldOrder.PickupPoint;
            Order.Code = _OldOrder.Code;
            Order.OrderStatus = _OldOrder.OrderStatus;
            NavigateBack();
            return;
        }

        private bool CheckField()
        {
            if (string.IsNullOrWhiteSpace(Order.Articl) ||
                Order.PickupPoint == null ||
                Order.OrderStatus == null)
                return false;
            return true;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = MBHelperLibrary.MBHelperLibrary.MessQuestion("Вы дейстительно хотите удалить заказ?");
                if (result)
                {
                    var prodOrders = Core.context.OrderProducts.Where(po => po.OrderID == Order.ID).ToList();
                    foreach (var ProdOrder in prodOrders)
                    {
                        Core.context.OrderProducts.Remove(ProdOrder);
                        Core.context.SaveChanges();
                    }

                    Core.context.Orders.Remove(Order);
                    Core.context.SaveChanges();

                    MBHelperLibrary.MBHelperLibrary.MessInformation("Заказ успешно удален");
                    NavigateBack();
                }
            }
            catch (Exception ex)
            {
                MBHelperLibrary.MBHelperLibrary.MessError($"Error: {ex}");
                return;
            }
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
                {
                    Order.UserID = UserData.User.ID;
                    Order.Code = (Core.context.Orders.OrderByDescending(o => o.Code).FirstOrDefault()?.Code ?? 0) + 1;

                }
                Core.context.Orders.AddOrUpdate(Order);
                Core.context.SaveChanges();
            }
            catch (Exception ex)
            {
                MBHelperLibrary.MBHelperLibrary.MessError($"Error: {ex}");
                return;
            }

            MBHelperLibrary.MBHelperLibrary.MessInformation(!isNew ? "Все изменения успешно сохранены" : "Заказ успешно создан");
            NavigateBack();

        }
    }

}
