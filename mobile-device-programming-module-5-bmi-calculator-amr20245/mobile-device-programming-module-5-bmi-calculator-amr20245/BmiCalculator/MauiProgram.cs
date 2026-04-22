using Microsoft.Maui;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;

namespace BmiCalculator
{
    /// <summary>
    /// Configures and builds the MAUI application.  This class registers the App
    /// type and any fonts or services the application uses.  It's called by
    /// platform-specific code when the app starts.
    /// </summary>
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    // Uncomment and add your own fonts here if you include
                    // fonts under the Resources/Fonts folder.  The default
                    // system fonts will be used otherwise.
                    // fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    // fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            return builder.Build();
        }
    }
}