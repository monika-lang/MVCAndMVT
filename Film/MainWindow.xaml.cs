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

namespace FilmInfo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Long.Click += LongInfoClick;
            Short.Click += ShortInfoClick;
        }

        private void LongInfoClick(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = null;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new LongInfo());
        }
        private void ShortInfoClick(object sender, RoutedEventArgs e) {
            MainFrame.Content = null;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new ShortInfo());
        }
    }
}