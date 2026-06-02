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
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page, IPagable
    {
        public string PageTitle => "Каталог стройматериалов";
        public string SearchText { get; set; } = "";
        public int QuantityIndex { get; set; } = 0;
        public int PriceIndex { get; set; } = 0;
        public int DiscountIndex { get; set; } = 0;
        public int FilterIndex { get; set; } = 0;
        public ProductsPage()
        {
            InitializeComponent();
            SetData();
        }

        // заполнение страницы данными из БД
        private void SetData()
        {
            ProductsList.ItemsSource = null;
            ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, QuantityIndex, PriceIndex, DiscountIndex, FilterIndex);

            if (MainWindow.User != null && MainWindow.User.RoleId != 3)
            {
                FiltersBlock.Visibility = Visibility.Visible;
                List<Manufacturer> manufacturers = DbControl.GetManufactuersList();
                manufacturers.Insert(0, new Manufacturer(0, "Все производители"));
                FilterBox.ItemsSource = manufacturers;

                OrdersButton.Visibility = Visibility.Visible;

                if (MainWindow.User.RoleId == 1)
                {
                    CreateButton.Visibility = Visibility.Visible;
                }
            }

        }

        private void OnEdit(object sender, SelectionChangedEventArgs e)
        {
            if (MainWindow.User != null && MainWindow.User.RoleId == 1)
                FrameContext.SetPage(new CreateEditProductsPage(ProductsList.SelectedItem as Product));
        }

        private void OnSearch(object sender, TextChangedEventArgs e)
        {
            SearchText = SearchBox.Text.Trim().ToLower();
            if (ProductsList != null)
            {
                ProductsList.ItemsSource = null;
                ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, QuantityIndex, PriceIndex, DiscountIndex, FilterIndex);
            }
        }

        private void OnSortQuantity(object sender, SelectionChangedEventArgs e)
        {
            QuantityIndex = QuantitySortBox.SelectedIndex;
            if (ProductsList != null)
            {
                ProductsList.ItemsSource = null;
                ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, QuantityIndex, PriceIndex, DiscountIndex, FilterIndex);
            }
        }

        private void OnSortPrice(object sender, SelectionChangedEventArgs e)
        {
            PriceIndex = PriceSortBox.SelectedIndex;
            if (ProductsList != null)
            {
                ProductsList.ItemsSource = null;
                ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, QuantityIndex, PriceIndex, DiscountIndex, FilterIndex);
            }
        }

        private void OnSortDiscount(object sender, SelectionChangedEventArgs e)
        {
            DiscountIndex = DiscountSortBox.SelectedIndex;
            if (ProductsList != null)
            {
                ProductsList.ItemsSource = null;
                ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, QuantityIndex, PriceIndex, DiscountIndex, FilterIndex);
            }
        }

        private void OnFilter(object sender, SelectionChangedEventArgs e)
        {
            FilterIndex = (FilterBox.SelectedItem as Manufacturer).Id;
            if (ProductsList != null)
            {
                ProductsList.ItemsSource = null;
                ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, QuantityIndex, PriceIndex, DiscountIndex, FilterIndex);
            }
        }

        private void OnCreate(object sender, RoutedEventArgs e)
        {
            if (MainWindow.User != null && MainWindow.User.RoleId == 1)
                FrameContext.SetPage(new CreateEditProductsPage(null));
        }
        private void OnToOrders(object sender, RoutedEventArgs e)
        {
            if (MainWindow.User != null && MainWindow.User.RoleId != 3)
                FrameContext.SetPage(new OrdersPage());
        }
    }
}
