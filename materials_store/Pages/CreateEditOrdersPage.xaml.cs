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
    /// Логика взаимодействия для CreateEditOrdersPage.xaml
    /// </summary>
    public partial class CreateEditOrdersPage : Page, IPagable
    {
        public OrdersProduct? OrdersProduct { get; set; }
        public string PageTitle => OrdersProduct != null ? $"{OrdersProduct.Product.Article}: редактирование" : "Добавление заказа";
        public CreateEditOrdersPage(OrdersProduct? ordersProduct)
        {
            OrdersProduct = ordersProduct;
            InitializeComponent();
            SetData();
        }

        private void SetData()
        {
            ProductsList.ItemsSource = DbControl.GetProductsList();
            StatusesList.ItemsSource = DbControl.GetStatusesList();
            ClientsList.ItemsSource = DbControl.GetClientsList();
            PickupPointsList.ItemsSource = DbControl.GetPickupPointsList();

            if (OrdersProduct != null)
            {
                ProductsList.SelectedIndex = OrdersProduct.ProductId - 1;
                StatusesList.SelectedIndex = OrdersProduct.Order.StatusId - 1;
                ClientsList.SelectedIndex = OrdersProduct.Order.UserId - 1;
                PickupPointsList.SelectedIndex = OrdersProduct.Order.PickupPointId - 1;
                QuantityBox.Text = OrdersProduct.Quantity.ToString();
                CodeBox.Text = OrdersProduct.Order.Code.ToString();
                OrderDatePicker.SelectedDate = DateTime.Parse(OrdersProduct.Order.OrderDate.ToString());
                DeliberyDatePicker.SelectedDate = DateTime.Parse(OrdersProduct.Order.DeliveryDate.ToString());
            }
            else
            {
                DestroyButton.Visibility = Visibility.Collapsed;
            }
        }

        private void OnDestroy(object sender, RoutedEventArgs e)
        {
            if (OrdersProduct != null)
            {
                var result = MessageBox.Show("Заказ будет удален", "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                if (result == MessageBoxResult.OK)
                {
                    DbControl.DestroyOrder(OrdersProduct);

                    FrameContext.SetPage(new OrdersPage());
                    MessageBox.Show("Вы удалили заказ", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void OnGoBack(object sender, RoutedEventArgs e)
        {
            FrameContext.SetPage(new OrdersPage());
        }

        // выявление и сохранение ошибок
        private List<string> ValidateFields()
        {
            List<string> errors = [];

            if (QuantityBox.Text.Trim() == "") errors.Add("Поле Количество не должно быть пустым");
            else
                try
                {
                    if (Convert.ToInt32(QuantityBox.Text) < 0) errors.Add("Поле Количество не должно быть меньше нуля");
                }
                catch
                {
                    errors.Add("Поле Количество должно быть числом");
                }
            
            if (OrderDatePicker.SelectedDate == null) errors.Add("Поле Дата заказа не должно быть пустым");
            if (DeliberyDatePicker.SelectedDate == null) errors.Add("Поле Дата доставки не должно быть пустым");

            return errors;
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            List<string> errors = ValidateFields();

            // проверка, правильно ли заполнены поля
            if (errors.Count == 0)
            {
                try
                {
                    if (OrdersProduct != null)
                    {
                        DbControl.CreateEditOrder(OrdersProduct, this);
                        FrameContext.SetPage(new OrdersPage());
                        MessageBox.Show("Вы изменили данные заказа", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        DbControl.CreateEditOrder(this);
                        FrameContext.SetPage(new OrdersPage());
                        MessageBox.Show("Вы добавили заказ", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch
                {
                    MessageBox.Show("Все поля должны быть заполнены, поле количество должно быть положительным целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                string message = "";
                foreach (var error in errors)
                    message += error + "\n";

                MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
