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

namespace PR3PM
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            winSlay.Content = new auth();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            winSlay.GoBack();
        }

        private void frContent_Content_ContentRendered(object sender, EventArgs e)
        {
            if (winSlay.CanGoBack)
            {
                GoBack.Visibility = Visibility.Visible;
            }
            else
            {
                GoBack.Visibility = Visibility.Hidden;
            }
        }
        private void frContent_Navigated(object sender, NavigationEventArgs e)
        {

        }

        private void ClickBack(object sender, RoutedEventArgs e)
        {

        }
    }
}
