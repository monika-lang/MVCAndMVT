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
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class LongInfo : Page
    {
        private void BackButton(object sender, RoutedEventArgs e)
        {
            MainWindow window = (MainWindow)Window.GetWindow(this);
            window.MainFrame.Content = null;
            window.MainFrame.Visibility = Visibility.Collapsed;
        }
        private void ActorClick (object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            App.selectedActor = (Actor)btn.Tag;
            MainWindow window = (MainWindow)Window.GetWindow(this);
            window.MainFrame.Content = null;
            window.MainFrame.Navigate(new ActorShow());
        }
        private void BackToMain(object sender, RoutedEventArgs e)
        {
            MainWindow window = (MainWindow)Window.GetWindow(this);
            window.MainFrame.Content = null;
            window.MainFrame.Visibility = Visibility.Collapsed;
        }
        public LongInfo()
        {
            InitializeComponent();
            Name.Text = $"Name: {App.film.Name}";
            Genre.Text = $"Genre: {App.film.Genre}";
            Director.Text = $"Director: {App.film.Director}";
            YearOfRelease.Text = $"Year of Release: {App.film.YearOfRelease}";
            Length.Text = $"Length: {App.film.Length}";
            Studio.Text = $"Studio: {App.film.Studio}";
            ActorButtons();
            Back.Click += BackButton;
        }
        private void ActorButtons()
        {
            foreach (var actor in App.film.Actors)
            {
                Button btn = new Button();
                btn.Tag = actor;
                btn.Content = $"Press to read about the actor: {actor.FirstName} {actor.SecondName}";
                btn.Click += ActorClick;
                Actors.Children.Add(btn);
            }
        }
    }
}
