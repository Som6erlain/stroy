using materials_store.Helpers;
using materials_store.Interfaces;
using materials_store.Molels;
using materials_store.Pages;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace materials_store
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static User? User { get; set; }
        public IPagable CurrentPage { get; set; }

        public MainWindow(User? user)
        {
            InitializeComponent();
            User = user;
            CurrentPage = new ProductsPage();

            // установка данных для навигации страницы
            FrameContext.MainWindow = this;
            FrameContext.MainWindowFrame = MainFrame;
            FrameContext.SetPage(CurrentPage);

            SetData();
        }

        // вывод данных конкретного пользователя
        private void SetData()
        {
            if (User != null)
                UserBlock.Text = User.UserData;
            else
                UserBlock.Text = "Гость";
        }

        // выход из аккаунта
        private void OnExit(object sender, RoutedEventArgs e)
        {
            User = null;
            new LoginWindow().Show();
            Close();
        }
    }
}