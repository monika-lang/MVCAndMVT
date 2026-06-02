using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Windows;

namespace RecipeBook
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public class Recipe
    {
        private string name;
        private string ingridients;
        private string instruments;
        private string instructions;

        public Guid Id { get; private set; }
        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
        public string Ingridients { get => ingridients;
            set
            {
                ingridients = value;
                OnPropertyChanged(nameof(Ingridients));
            } }
        public string Instruments {
            get => instruments;
            set
            {
                instruments = value;
                OnPropertyChanged(nameof(Instruments));
            }
        }
        public string Instructions { get => instructions;
            set
            {
                instructions = value;
                OnPropertyChanged(nameof(Instructions));
            } }

        public event PropertyChangedEventHandler PropertyChanged;

        public Recipe()
        {
            Id = Guid.NewGuid();
        }

        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(name));
        }

        public static bool operator==(Recipe recipe1, Recipe recipe2)
        {
            return recipe1.Id == recipe2.Id;
        }
        public static bool operator!=(Recipe recipe1, Recipe recipe2)
        {
            return !(recipe1.Id == recipe2.Id);
        }
    }
    public partial class App : Application
    {
        public static List<Recipe> recipes = new();
        public static Recipe? selectedRecipe = null;
        public static bool EditMode = false;
    }

}
