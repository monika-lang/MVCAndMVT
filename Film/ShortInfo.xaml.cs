using System;
using System.Collections.Generic;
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
    /// Interaction logic for ShortInfo.xaml
    /// </summary>
    public partial class ShortInfo : Page
    {
        private void BackButton(object sender, RoutedEventArgs e)
        {
            MainWindow window = (MainWindow)Window.GetWindow(this);
            window.MainFrame.Content = null;
            window.MainFrame.Visibility = Visibility.Collapsed;
        }
        public ShortInfo()
        {
            InitializeComponent();
            Name.Text = $"Film Name: {App.film.Name}";
            YearOfRelease.Text = $"Year of release: {App.film.YearOfRelease}";
            Genre.Text = $"Film Genre: {App.film.Genre}";
            Back.Click += BackButton;
        }
    }
}
