using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace BmiCalculator
{
    /// <summary>
    /// Page 3: Displays a set of resources related to BMI and healthy weight.
    /// Each button opens a web page using the system browser.  The final button
    /// pops the page off the navigation stack to return to the previous page.
    /// </summary>
    public partial class ResourcesPage : ContentPage
    {
        public ResourcesPage()
        {
            InitializeComponent();
        }

        private async Task OpenLink(string url)
        {
            try
            {
                await Launcher.OpenAsync(new Uri(url));
            }
            catch (Exception)
            {
                // If opening fails we silently catch the exception.  In a
                // production app you might alert the user or log the error.
            }
        }

        private async void OnResource1Clicked(object sender, EventArgs e) => await OpenLink("https://www.cdc.gov/healthyweight/assessing/bmi/index.html");
        private async void OnResource2Clicked(object sender, EventArgs e) => await OpenLink("https://www.who.int/news-room/fact-sheets/detail/obesity-and-overweight");
        private async void OnResource3Clicked(object sender, EventArgs e) => await OpenLink("https://www.mayoclinic.org/healthy-lifestyle/weight-loss/in-depth/bmi-calculator/art-20046382");
        private async void OnResource4Clicked(object sender, EventArgs e) => await OpenLink("https://www.nhs.uk/common-health-questions/healthy-weight/what-is-body-mass-index-bmi/");
        private async void OnResource5Clicked(object sender, EventArgs e) => await OpenLink("https://www.health.harvard.edu/staying-healthy/the-body-mass-index-facts-and-measurements");

        private async void OnGoBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}