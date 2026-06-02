using materials_store.Helpers;
using materials_store.Interfaces;
using materials_store.Molels;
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

namespace materials_store.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page, IPagable
    {
        public string PageTitle => "Список заказов";
        public OrdersPage()
        {
            InitializeComponent();

            // обновление и установка данных списка для вывода
            OrdersList.ItemsSource = null;
            OrdersList.ItemsSource = DbControl.GetOrdersList();
        }

        private void OnGoBack(object sender, RoutedEventArgs e)
        {
            FrameContext.SetPage(new ProductsPage());
        }

        private void OnCreate(object sender, RoutedEventArgs e)
        {
            FrameContext.SetPage(new CreateEditOrdersPage(null));
        }

        private void OnEdit(object sender, SelectionChangedEventArgs e)
        {
            FrameContext.SetPage(new CreateEditOrdersPage(OrdersList.SelectedItem as OrdersProduct));
        }
    }
}
