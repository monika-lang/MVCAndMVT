using System.Configuration;
using System.Data;
using System.Windows;

namespace FilmInfo
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public class Actor
    {
        private string first_name;
        private string second_name;
        private string family_name;
        private string role;

        public string FirstName
        {
            get => first_name;
            set => first_name = value;
        }
        public string SecondName
        {
            get => second_name;
            set => second_name = value;
        }
        public string FamilyName
        {
            get => family_name;
            set => family_name = value;
        }
        public string Role
        {
            get => role;
            set => role = value;
        }
    }
    public class Film
    {
        private string name;
        private string genre;
        private string director;
        private int yearOfRelease;
        private TimeSpan length;
        private string studio;
        private List<Actor> actors;

        public string Name
        {
            get => name;
            set => name = value;
        }
        public string Genre
        {
            get => genre;
            set => genre = value;
        }
        public string Director
        {
            get => director;
            set => director = value;
        }
        public int YearOfRelease
        {
            get => yearOfRelease;
            set => yearOfRelease = value;
        }
        public TimeSpan Length
        {
            get => length;
            set => length = value;
        }
        public string Studio
        {
            get => studio;
            set => studio = value;
        }
        public List<Actor> Actors
        {
            get => actors;
            set => actors = value;
        }
    }
    public partial class App : Application
    {
        public static Film film = new Film { 
            Name = "Project \"Hail Mary\"",
            Genre = "Science Fiction",
            Director = "Phil Lord and Christopher Miller",
            YearOfRelease = 2026,
            Length = new(2, 36, 0),
            Studio = "Amazon MGM Studios",
            Actors = new List<Actor>
            {
                new Actor{FirstName = "Ryan", SecondName="Gosling", FamilyName ="Thomas", Role="Dr. Ryland Grace"},
                new Actor{FirstName = "Ryan", SecondName="Hüller", Role="Eva Stratt"},
                new Actor{FirstName = "James", SecondName="Ortiz", Role="Rocky"},
                new Actor{FirstName = "Lionel", SecondName="Boyce", Role="Carl"},
                new Actor{FirstName = "Ken", SecondName="Leung", Role="Yao Li-Jie"},
                new Actor{FirstName = "Milana", SecondName="Vayntrub",  Role="Olesya Ilyukhina"},
                new Actor{FirstName = "Priya", SecondName="Kansara", Role="Mary"}
            }
        };
        public static Actor? selectedActor { get; set; }
    }

}
