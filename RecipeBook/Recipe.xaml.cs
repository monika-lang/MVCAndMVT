using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RecipeBook
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class RecipeShow : Page
    {
        public RecipeShow()
        {
            InitializeComponent();
            Loaded += Recipe_Show;
            Return.Click += ReturnOnClick;
            Save.Click += SaveOnClick;
        }

        private void ReturnOnClick(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            if (window is MainWindow mainWindow)
            {
                mainWindow.MainFrame.Content = null;
                mainWindow.MainFrame.Visibility = Visibility.Collapsed;
            }
        }
        private void SaveOnClick(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            bool found = false;
            for (int i = 0; i < App.recipes.Count; i++)
            {
                if (App.recipes[i] == App.selectedRecipe)
                {
                    App.recipes[i] = App.selectedRecipe;
                    found = !found;
                    break;
                }
            }
            var btn = new Button();
            if (!found) {
                App.recipes.Add(App.selectedRecipe);
                btn.Content = $"Press to read Recipe: \"{App.selectedRecipe.Name}\"";
                btn.Tag = App.selectedRecipe;
            }
            string json = JsonSerializer.Serialize(App.recipes);
            File.WriteAllText(AppContext.BaseDirectory + "\\recipes.json", json);
            if (window is MainWindow mainWindow)
            {
                btn.Click += mainWindow.RecipeButton_OnClick;
                mainWindow.stackPanel.Children.Add(btn);
                mainWindow.MainFrame.Content = null;
                mainWindow.MainFrame.Visibility = Visibility.Collapsed;
            }
        }
        private void Recipe_Show(object sender, RoutedEventArgs e)
        {
            bool write_in = App.EditMode;
            if (App.selectedRecipe is null)
            {
                App.selectedRecipe = new Recipe();
                write_in = true;
            }
            if (write_in)
            {
                Save.Visibility = Visibility.Visible;
                Return.Visibility = Visibility.Collapsed;
                ReadName.Visibility = Visibility.Collapsed;
                EditName.Visibility = Visibility.Visible;
                Binding nameBind = new Binding("Name");
                nameBind.Source = App.selectedRecipe;
                nameBind.Mode = BindingMode.TwoWay;
                EditName.SetBinding(TextBox.TextProperty, nameBind);
                Binding ingridientBind = new Binding("Ingridients");
                ingridientBind.Source = App.selectedRecipe;
                ingridientBind.Mode = BindingMode.TwoWay;
                Ingridients.SetBinding(TextBox.TextProperty, ingridientBind);
                Binding instrumentBind = new Binding("Instruments");
                instrumentBind.Source = App.selectedRecipe;
                instrumentBind.Mode = BindingMode.TwoWay;
                Instruments.SetBinding(TextBox.TextProperty, instrumentBind);
                Binding instructionBind = new Binding("Instructions");
                instructionBind.Source = App.selectedRecipe;
                instructionBind.Mode = BindingMode.TwoWay;
                Instructions.SetBinding (TextBox.TextProperty, instructionBind);
            }
            else
            {
                Save.Visibility = Visibility.Collapsed;
                Return.Visibility = Visibility.Visible;
                ReadName.Visibility = Visibility.Visible;
                EditName.Visibility = Visibility.Collapsed;
                ReadName.Text = App.selectedRecipe.Name;
                Binding ingridientBind = new Binding("Ingridients");
                ingridientBind.Source = App.selectedRecipe;
                ingridientBind.Mode = BindingMode.OneWay;
                Ingridients.SetBinding(TextBox.TextProperty, ingridientBind);
                Ingridients.IsReadOnly = true;
                Binding instrumentBind = new Binding("Instruments");
                instrumentBind.Source = App.selectedRecipe;
                instrumentBind.Mode = BindingMode.OneWay;
                Instruments.SetBinding(TextBox.TextProperty, instrumentBind);
                Instruments.IsReadOnly = true;
                Binding instructionBind = new Binding("Instructions");
                instructionBind.Source = App.selectedRecipe;
                instructionBind.Mode = BindingMode.OneWay;
                Instructions.SetBinding(TextBox.TextProperty, instructionBind);
                Instructions.IsReadOnly = true;
            }
            App.EditMode = false;
        }
    }
}
