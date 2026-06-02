using System.Configuration;
using System.Data;
using System.Windows;

namespace Spendings
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Dictionary<Guid,int> spendings = new();
    }

}
