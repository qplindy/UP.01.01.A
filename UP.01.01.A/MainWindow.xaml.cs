using System;
using System.Collections.Generic;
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

namespace UP._01._01.A
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Событие которое вызывается при навигации между страницами.
        /// Меняет видимость ФИО и меняет название окна.
        /// </summary>
        /// <param name="sender">Данные события</param>
        /// <param name="e">Источник события</param>
        private void Frame_Navigated(object sender, NavigationEventArgs e)
        {
            Frame fr = sender as Frame;
            Title = (fr.Content as Page).Title;
            txtUserName.Visibility = UserData.IsAuth ? Visibility.Visible : Visibility.Collapsed;

            txtUserName.Text = UserData.User?.Famil ?? "";

        }

    }
}
