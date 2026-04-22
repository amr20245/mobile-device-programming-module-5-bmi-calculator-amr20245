using Microsoft.Maui.Controls;

namespace BmiCalculator
{
    /// <summary>
    /// The root application class.  It sets the main page of the app to a
    /// NavigationPage so that pages can be pushed and popped on a navigation stack.
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Set the main page to a NavigationPage so that the stack
            // based navigation API can be used throughout the app.
            MainPage = new NavigationPage(new MainPage());
        }
    }
}