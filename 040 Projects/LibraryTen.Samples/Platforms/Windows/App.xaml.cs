// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace LibraryTen.Samples.WinUI
{
    using Microsoft.UI.Xaml;

    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();
            this.UnhandledException += (sender, e) => { /* Safety logging */ };
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        private void ApplyCustomWindowsResources()
        {
            // Define your keys
            var flyoutKeys = new[]
            {
                "TimePickerFlyoutPresenterSpacerFill",
                "TimePickerFlyoutPresenterBackground",
                "TimePickerFlyoutButtonBackground" // Example
            };

            // Define your value (Logic to pick color based on current theme if needed)
            var currentTheme = /*Microsoft.Maui.Controls.*/this.RequestedTheme;

            // Example: Make it Red in Dark mode, Blue in Light mode, or Silver always
            var brushColor = currentTheme == ApplicationTheme.Dark
                ? Microsoft.UI.Colors.DarkRed
                : Microsoft.UI.Colors.Silver;

            var solidBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(brushColor);

            // Call your Library Extension
            LibraryTen.Handler.PlatformExtensions.UpdateApplicationResourceValues(flyoutKeys, solidBrush);
        }

    }

}
