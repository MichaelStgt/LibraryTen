namespace LibraryTen.Samples
{
    using LibraryTen.Samples.Resources;
    using Syncfusion.Maui.Toolkit.Themes;
#if WINDOWS
    using Microsoft.Maui.Platform;
#endif

    /// <summary>
    /// The app.
    /// </summary>
    public partial class App : Application
    {
        public bool IsInitialized
        {
            get; set;
        }

        /// <summary>
        /// Update the theme.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        /// <exception cref="Exception"></exception>
        private void UpdateTheme(object sender, System.EventArgs e)
        {
            ICollection<ResourceDictionary> mergedDictionaries = Application.Current!.Resources.MergedDictionaries;
            if (mergedDictionaries != null)
            {
                var theme = mergedDictionaries.OfType<SyncfusionThemeResourceDictionary>().FirstOrDefault();
                if (theme != null)
                {
                    if (theme.VisualTheme is SfVisuals.MaterialDark)
                    {
                        // theme.VisualTheme = SfVisuals.MaterialLight;
                        theme.VisualTheme = SfVisuals.CustomLightTheme;
                    }
                    else
                    {
                        // theme.VisualTheme = SfVisuals.MaterialDark;
                        theme.VisualTheme = SfVisuals.CustomDarkTheme;
                    }
                }
            }
        }
        /// <summary>
        /// Update syncfusion toolkit theme.
        /// </summary>
        /// <param name="requestedTheme">The requested theme.</param>
        /// <exception cref="Exception"></exception>
        /// <returns>A Task</returns>
        public async static Task UpdateSyncfusionToolkitTheme(AppTheme? requestedTheme)
        {
            ICollection<ResourceDictionary>? mergedDictionaries = Application.Current!.Resources.MergedDictionaries;
            SyncfusionThemeResourceDictionary? theme = mergedDictionaries.OfType<SyncfusionThemeResourceDictionary>().FirstOrDefault();
            ApplicationColors? colors = mergedDictionaries.OfType<LibraryTen.Samples.Resources.ApplicationColors>().FirstOrDefault();
            if (theme != null)
            {
                if (requestedTheme == AppTheme.Dark && theme.VisualTheme == SfVisuals.MaterialLight)
                {
                    theme.VisualTheme = SfVisuals.MaterialDark;
                    // theme.VisualTheme = SfVisuals.CustomDarkTheme;

                    var x = mergedDictionaries.OfType<LightTheme>().FirstOrDefault();
                    if (x != null)
                    {
                        mergedDictionaries.Remove(x);
                    }
                    // var x = mergedDictionaries.Where();
                    mergedDictionaries.Add(new LibraryTen.Samples.Resources.DarkTheme());
                    var hasValue = theme.TryGetValue("PrimaryBackground", out object primaryColor);

                    if (hasValue)
                    {
                        var c = (Color)primaryColor;
                    }
                }
                else if (requestedTheme == AppTheme.Dark && theme.VisualTheme == SfVisuals.CustomLightTheme)
                {
                    // theme.VisualTheme = SfVisuals.MaterialDark;
                    theme.VisualTheme = SfVisuals.CustomDarkTheme;

                    var x = mergedDictionaries.OfType<LightTheme>().FirstOrDefault();
                    if (x != null)
                    {
                        mergedDictionaries.Remove(x);
                    }
                    // var x = mergedDictionaries.Where();
                    mergedDictionaries.Add(new LibraryTen.Samples.Resources.DarkTheme());
                }
                else if (requestedTheme == AppTheme.Light && theme.VisualTheme == SfVisuals.MaterialDark)
                {
                    theme.VisualTheme = SfVisuals.MaterialLight;
                    // theme.VisualTheme = SfVisuals.CustomLightTheme;
                    var x = mergedDictionaries.OfType<DarkTheme>().FirstOrDefault();
                    if (x != null)
                    {
                        mergedDictionaries.Remove(x);
                    }
                    // mergedDictionaries.Add(new LibraryTen.Samples.Resources.LightTheme());
                    // var hasValue = theme.TryGetValue("PrimaryBackground", out object primaryColor);
                    //bool? hasValue = colors?.TryGetValue("FlyoutBackground", out object primaryColor);

                    //if (hasValue == true)
                    //{
                    //    primaryColor = Microsoft.Maui.Graphics.Colors.Yellow;
                    //}
                }
                else if (requestedTheme == AppTheme.Light && theme.VisualTheme == SfVisuals.CustomDarkTheme)
                {
                    theme.VisualTheme = SfVisuals.CustomLightTheme;
                    // theme.VisualTheme = SfVisuals.CustomLightTheme;
                    var x = mergedDictionaries.OfType<DarkTheme>().FirstOrDefault();
                    if (x != null)
                    {
                        mergedDictionaries.Remove(x);
                    }


                    //bool? hasValue = colors?.TryGetValue("Primary", out object primaryColor);

                    //if (hasValue == true)
                    //{
                    //    primaryColor = Microsoft.Maui.Graphics.Colors.Yellow;
                    //}

                    var lightThemeColors = new LibraryTen.Samples.Resources.LightTheme();
                    mergedDictionaries.Add(lightThemeColors);
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="App"/> class.
        /// </summary>
        public App()
        {
            if (!this.IsInitialized)
            {
                this.InitializeApplication();
            }

            this.InitializeComponent();


            // 2. Listen for Theme Changes (Light <-> Dark)
            this.RequestedThemeChanged += async (s, e) =>
            {
                await UpdateSyncfusionToolkitTheme(e.RequestedTheme);
                await UpdateNativeWindowsStyles();
            };
        }

        private async void InitializeApplication()
        {
            if (App.Current?.UserAppTheme != AppInfo.RequestedTheme)
            {
                App.Current?.UserAppTheme = AppInfo.RequestedTheme;
            }

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                Debug.WriteLine(e.ExceptionObject.ToString());
            };

            DataSeedingService? x = DataSeedingService.Current;
            await x!.LoadCurrenciesIfNeededAsync().ConfigureAwait(false);
            this.IsInitialized = true;
        }

        /// <summary>
        /// On start.
        /// </summary>
        protected async override void OnStart()
        {
            base.OnStart();
            // Initialize the Syncfusion Theme
            await UpdateSyncfusionToolkitTheme(AppInfo.RequestedTheme);
            // 3. Run the update immediately on startup
            await UpdateNativeWindowsStyles();
        }

        /// <summary>
        /// Reads MAUI Resources and overrides Native Windows Resources
        /// </summary>
        private static Task UpdateNativeWindowsStyles()
        {
            return Task.CompletedTask;
#if WINDOWS
            // A. Define the Native Windows Keys you want to override

#pragma warning disable CS0162 // Unreachable code detected
            var flyoutKeys = new[]
            {
                "ComboBoxBorderBrush",
                "DatePickerButtonBorderBrush",
                "DatePickerButtonBorderBrushPointerOver",
                "TimePickerSpacerFill",
                "TimePickerFlyoutPresenterSpacerFill", 
                // "TimePickerFlyoutPresenterBackground", 
                // Add any other specific WinUI keys here
            };


            string lightKey = "Gray100"; // Example: Look for <Color x:Key="Gray100">...</Color>
            string darkKey = "Gray900"; // Example: Look for <Color x:Key="Gray900">...</Color>

            // B. Get the correct color using our helper
            Color? resolvedColor = GetColorForTheme(lightKey, darkKey);
            resolvedColor = LibraryTen.Extensions.ApplicationExtensions.GetColorForTheme(lightKey, darkKey);
            Microsoft.UI.Xaml.Media.SolidColorBrush nativeBrush;

            if (false && resolvedColor != null)
            {
                nativeBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(resolvedColor.ToWindowsColor())
                {
                    Opacity = 0.5
                };
            }
            else
            {
                resolvedColor = App.Current!.RequestedTheme == AppTheme.Dark ? Microsoft.Maui.Graphics.Colors.Red : Microsoft.Maui.Graphics.Colors.Green;
                nativeBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(resolvedColor.ToWindowsColor())
                {
                    Opacity = 1
                };
            }

            LibraryTen.Handler.PlatformExtensions.UpdateApplicationResourceValues(flyoutKeys, nativeBrush);
#pragma warning restore CS0162 // Unreachable code detected
#endif
        }

        /// <summary>
        /// Update native windows styles version1.
        /// </summary>
        private static void UpdateNativeWindowsStylesVersion1()
        {
#if WINDOWS
            // A. Define the Native Windows Keys you want to override
            var flyoutKeys = new[]
            {
                "TimePickerSpacerFill",
                "TimePickerFlyoutPresenterSpacerFill", 
                // "TimePickerFlyoutPresenterBackground", 
                // Add any other specific WinUI keys here
            };

            // B. Resolve the Color from your MAUI ResourceDictionary (Colors.xaml)
            // Example: Let's say you want the spacer to match your "Secondary" or "Gray200" resource
            Color mauiColor = Microsoft.Maui.Graphics.Colors.LightGray; // Default fallback

            string lightKey = "Gray200"; // Example: Look for <Color x:Key="Gray200">...</Color>
            string darkKey = "Gray600"; // Example: Look for <Color x:Key="Gray600">...</Color>

            // --- Execution ---

            // 1. Get the correct color using our helper
            Color? resolvedColor = GetColorForTheme(lightKey, darkKey);
            Microsoft.UI.Xaml.Media.SolidColorBrush nativeBrush;
            if (resolvedColor != null)
            {
                nativeBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(resolvedColor.ToWindowsColor());
            }
            else
            {
                resolvedColor = App.Current!.RequestedTheme == AppTheme.Dark ? Microsoft.Maui.Graphics.Colors.Red : Microsoft.Maui.Graphics.Colors.Green;
                nativeBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(resolvedColor.ToWindowsColor());
            }

            LibraryTen.Handler.PlatformExtensions.UpdateApplicationResourceValues(flyoutKeys, nativeBrush);

            // Try to find a specific resource key defined in your Styles/Colors.xaml
            // if (App.Current!.Resources.TryGetValue("Gray200", out var resourceValue) && resourceValue is Color foundColor)
            if (App.Current!.Resources.TryGetValue("PrimaryXXX", out var resourceValue) && resourceValue is Color foundColor)
            {
                mauiColor = foundColor;
            }
            // OR simply use the current requested theme to decide logic
            else
            {
                // Fallback logic if resource not found
                mauiColor = App.Current.RequestedTheme == AppTheme.Dark ? Microsoft.Maui.Graphics.Colors.Black : Microsoft.Maui.Graphics.Colors.WhiteSmoke;
                mauiColor = App.Current.RequestedTheme == AppTheme.Dark ? Microsoft.Maui.Graphics.Colors.Red : Microsoft.Maui.Graphics.Colors.Green;
            }

            Windows.UI.Color nativeColor = mauiColor.ToWindowsColor();
            Microsoft.UI.Xaml.Media.SolidColorBrush nativeBrush2 = new Microsoft.UI.Xaml.Media.SolidColorBrush(nativeColor);

            // D. Call your LibraryTen Extension
            LibraryTen.Handler.PlatformExtensions.UpdateApplicationResourceValues(flyoutKeys, nativeBrush);
#endif
        }

        /// <summary>
        /// Get color for theme.
        /// </summary>
        /// <param name="lightResourceKey">The light resource key.</param>
        /// <param name="darkResourceKey">The dark resource key.</param>
        /// <returns>A Color?</returns>
        private static Color? GetColorForTheme(string lightResourceKey, string darkResourceKey)
        {
            // 1. Determine which key to look for based on the current requested theme
            var theme = App.Current!.RequestedTheme;
            string keyToUse = (theme == AppTheme.Dark) ? darkResourceKey : lightResourceKey;

            // 2. Look up the color in the MAUI Global Resources (Colors.xaml)
            if (App.Current.Resources.TryGetValue(keyToUse, out var value) && value is Color color)
            {
                return color;
            }

            // 3. Return null if not found (caller can decide fallback)
            System.Diagnostics.Debug.WriteLine($"[App.xaml.cs] Could not find Color resource: {keyToUse}");
            return null;
        }

        // refer to this location to get a sample:
        // https://www.nuget.org/packages/Plugin.Maui.Theme/9.2.2
        //private IThemeService ThemeService
        //{
        //    get; set;
        //}

        //public App(IThemeService themeService)
        //{
        //    InitializeComponent();
        //    UpdateSyncfusionToolkitTheme(Application.Current!.RequestedTheme);
        //    this.ThemeService = themeService;

        //    this.ThemeService.InitAppResources(Resources)
        //                .AddThemes(new KeyValuePair<int, ResourceDictionary>(99, new LightTheme()))
        //                .AddThemes(new KeyValuePair<int, ResourceDictionary>(100, new DarkTheme()));
        //    // .AddThemes(new LightTheme(), new DarkTheme());

        //    themeService.ThemeChanged += ThemeService_ThemeChanged;

        //}

        //private void ThemeService_ThemeChanged(object? sender, ThemeChangedEventArgs e)
        //{
        //    this.ThemeService.ChangeTheme(99);
        //}


    }
}