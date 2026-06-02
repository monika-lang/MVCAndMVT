using System.Runtime.Serialization;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace RecipeBook
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public void RecipeButton_OnClick(object sender, RoutedEventArgs args)
        {
            Button btn = (Button)sender;
            App.selectedRecipe = btn.Tag as Recipe;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new RecipeShow());
        }
        private void EditButton_OnClick(object sender, RoutedEventArgs args)
        {
            if (App.EditMode)
            {
                App.EditMode = false;
                foreach(var button in stackPanel.Children)
                {
                    if (button is Button btn)
                    {
                        var recipe = btn.Tag as Recipe;
                        btn.Content = $"Press to read Recipe: \"{recipe.Name}\"";
                    }
                }
                Edit.Content = "Change to Edit Mode";
                Permission.Text = "Read Mode";
            }
            else
            {
                App.EditMode = true;
                foreach (var button in stackPanel.Children)
                {
                    if (button is Button btn)
                    {
                        var recipe = btn.Tag as Recipe;
                        btn.Content = $"Press to edit Recipe: \"{recipe.Name}\"";
                    }
                }
                Edit.Content = "Change to Read Mode";
                Permission.Text = "Edit Mode";
            }
        }
        private void CreateButton_OnClick(object sender, RoutedEventArgs args)
        {
            App.selectedRecipe = null;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new RecipeShow());
        }
        public MainWindow()
        {
            try
            {
                App.recipes = JsonSerializer.Deserialize<List<Recipe>>(File.ReadAllText(AppContext.BaseDirectory + "\\recipes.json"));
            }
            catch
            {
                App.recipes = new List<Recipe>();
            }
            InitializeComponent();
            Edit.Content = "Change to Edit Mode";
            Edit.Click += EditButton_OnClick;
            Create.Click += CreateButton_OnClick;
            Permission.Text = "Read Mode";
            Show_recipes();
        }
        private void Show_recipes()
        {
            foreach (var recipe in App.recipes)
            {
                Button button = new Button();
                button.Content = $"Press to read Recipe: \"{recipe.Name}\"";
                button.Tag = recipe;
                button.Click += RecipeButton_OnClick;
                stackPanel.Children.Add(button);
            }
        }
    }
}