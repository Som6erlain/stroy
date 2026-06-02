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
using System.IO;

namespace materials_store.Pages
{
    /// <summary>
    /// Логика взаимодействия для CreateEditProductsPage.xaml
    /// </summary>
    public partial class CreateEditProductsPage : Page, IPagable
    {
        public Product? Product { get; set; }
        public string PageTitle => Product != null ? $"{Product.Name.Name}: редактирование" : "Добавление товара";
        public CreateEditProductsPage(Product? product)
        {
            Product = product;
            InitializeComponent();

            PrepareFields();
        }

        private void OnGoBack(object sender, RoutedEventArgs e)
        {
            FrameContext.SetPage(new ProductsPage());
        }

        // установка значений полям, если редактируется товар
        private void PrepareFields()
        {
            MeasureUnitsList.ItemsSource = DbControl.GetMeasureUnitsList();
            NamingList.ItemsSource = DbControl.GetProductNamingsList();
            CategoriesList.ItemsSource = DbControl.GetCategoriesList();
            SuppliersList.ItemsSource = DbControl.GetSuppliersList();
            ManufacturersList.ItemsSource = DbControl.GetManufactuersList();

            if (Product != null)
            {
                IdBox.Text = Product.Id.ToString();
                ArticleBox.Text = Product.Article;
                ImagePreview.Source = new BitmapImage(new Uri(Product.ImagePath));
                NamingList.SelectedIndex = Product.NameId - 1;
                CategoriesList.SelectedIndex = Product.CategoryId - 1;
                SuppliersList.SelectedIndex = Product.SupplierId - 1;
                ManufacturersList.SelectedIndex = Product.ManufacturerId - 1;
                MeasureUnitsList.SelectedIndex = Product.MeasureUnitId - 1;
                descriptionBox.Text = Product.Description;
                PriceBox.Text = Product.Price.ToString();
                QuantityBox.Text = Product.Quantity.ToString();
                DiscountBox.Text = Product.Discount.ToString();
            }
            else
            {
                IdBlock.Visibility = Visibility.Collapsed;
                DestroyButton.Visibility = Visibility.Collapsed;
                ImagePreview.Source = new BitmapImage(new Uri(Path.Combine(Directory.GetCurrentDirectory(), "Images", "picture.png")));
            }
        }

        private void OnDestroy(object sender, RoutedEventArgs e)
        {
            
        }

        private void OnUpload(object sender, RoutedEventArgs e)
        {
            
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
