using materials_store.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace materials_store.Helpers
{
    public static class FrameContext
    {
        public static Frame? MainWindowFrame {  get; set; }
        public static MainWindow? MainWindow {  get; set; }

        public static void SetPage(IPagable page)
        {
            if (MainWindow != null && MainWindowFrame != null)
            {
                MainWindow.CurrentPage = page;
                MainWindow.TitleBlock.Text = MainWindow.CurrentPage.PageTitle;
                MainWindowFrame.Navigate(MainWindow.CurrentPage);
            }
        }
    }
}
