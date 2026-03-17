using Microsoft.Extensions.DependencyInjection;

namespace RandomStudentPicker
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.MainPage())
            {
                BarBackgroundColor = Colors.DarkBlue,
                BarTextColor = Colors.White
            };
        }
    }
}