using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio04_20070401
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new Ejercicio4(); 
        }
    }
}