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
    /// Interaction logic for Actor.xaml
    /// </summary>
    public partial class ActorShow : Page
    {
        public ActorShow()
        {
            InitializeComponent();
            FullName.Text = $"Full name: {App.selectedActor.FirstName} {App.selectedActor.SecondName} {App.selectedActor.FamilyName}";
            Role.Text = $"Plays: {App.selectedActor.Role}";
            Back.Click += ReturnToLongInfo;
        }

        private void ReturnToLongInfo(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            if (window is MainWindow mainWindow)
            {
                mainWindow.MainFrame.Content = null;
                mainWindow.MainFrame.Navigate(new LongInfo());
            }
        }
    }
}
