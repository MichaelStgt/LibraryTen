// #pragma warning disable CA1416 // Validate platform compatibility
[assembly: XamlCompilation(XamlCompilationOptions.Compile)]
namespace LibraryTen.Samples
{
    using CommunityToolkit.Maui;
    using CommunityToolkit.Maui.ApplicationModel;
    using CommunityToolkit.Maui.Media;
    using CommunityToolkit.Maui.Storage;
    using LibraryTen.Authentication;
    using LibraryTen.Samples.Internal;
    using LibraryTen.Samples.Resources;
    using LibraryTen.Services;
    using MVVMBase.Abstractions;
    using Syncfusion.Maui.Toolkit.Hosting;
    using System.Diagnostics;
    using MVVMBaseTen.Common;

    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            if (Debugger.IsAttached)
            {
                // For Testing Purposes, we can override the Application Language
                // Do these, before any other stuff is done
                Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("de-DE");
                // Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("en-US");
                Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture; // new System.Globalization.CultureInfo("en-US");
                // Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("en-US"); // Thread.CurrentThread.CurrentCulture;
                // Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("en-GB"); // Thread.CurrentThread.CurrentCulture;
                // Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("de-DE"); // Thread.CurrentThread.CurrentCulture;
            }

            MauiAppBuilder builder = MauiApp.CreateBuilder();
            Type[] inputElement = [typeof(Entry)];
            builder
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont(FontDefinitions.DefaultBlackFileName, FontDefinitions.DefaultBlackFontFamily);
                    fonts.AddFont(FontDefinitions.DefaultMediumFileName, FontDefinitions.DefaultMediumFontFamily);
                    fonts.AddFont(FontDefinitions.DefaultRegularFileName, FontDefinitions.DefaultRegularFontFamily);
                    //fonts.AddFont(FontDefinitions.DefaultBlackFileName, FontDefinitions.DefaultRegularFontFamily);
                    fonts.AddFont(FontDefinitions.DefaultMonoMediumFileName, FontDefinitions.DefaultMonoMediumFontFamily);
                    fonts.AddFont(FontDefinitions.DefaultMonoRegularFileName, FontDefinitions.DefaultMonoRegularFontFamily);
                    fonts.AddFont(FontDefinitions.MaterialDesignIconsFileName, FontDefinitions.MaterialDesignIconsFontFamily);
                })
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseLibraryToolkit()
                // .InputElementBorder(removeBorder: true, args: inputElement)
                .InputElementBorder(removeBorder: false, args: inputElement)
                .ConfigureSyncfusionToolkit();

            builder.Services.AddSingleton<DatabaseContext>();

            RegisterEssentials(builder.Services);

            RegisterDependencies(builder);
            // RegisterNavigation(builder);
            // Take care about that if we want to register differnet Views as a DI, we need to do this manually, as the convention based registration only registers ViewModels, not Views. We can do this in a more generic way, but for now we do this manually
            builder.RegisterSingletonServices(typeof(ISingletonDependency));
            builder.RegisterSingletonServices(typeof(ITransientDependency));
            // RegisterNavigation(builder);
            // 


            builder.InitializeServiceHelper();
            builder.Services.AddHybridWebViewDeveloperTools();
            // AppPreferences.UseBiometrics = true;
            //#if DEBUG
            //            builder.Services.AddHybridWebViewDeveloperTools();
            //            // builder.Logging.AddDebug();
            //#endif
            return builder.Build();
        }

        private static void RegisterNavigation(in MauiAppBuilder builder)
        {
            // builder.Services.AddTransientWithShellRoute<CurrencyModelDetailView, CurrencyModelDetailViewModel>();
            // builder.Services.AddTransientWithShellRoute<CollectionViewSample, PersonalInformationViewModel>();
            //builder.Services.AddTransient<SfTimePickerSamplesPage>();
            //builder.Services.AddTransient<SfColorsPage>();

            // builder.Services.AddTransientWithShellRoute<SfTimePickerSamplesPage, ToolkitSampleViewModel>();
            // builder.Services.AddTransientWithShellRoute<SfColorsPage, ToolkitSampleViewModel>();


            // builder.Services.AddTransient<FuncToBindingViewModel>();
            // builder.Services.AddTransient<FuncToBindingViewModel>();
            // builder.Services.AddTransient<FuncToBindingPage>();
            return;
            // this does not make sense, as we create the AppShell in the App constructor or CreateWindow
            // builder.Services.AddSingleton<AppShellViewModel>();
            // builder.Services.AddTransient<AppShell>();

            return;
            builder.Services.AddSingleton<ProductsViewModel>();
            builder.Services.AddSingleton<ProductsPage>();
            builder.Services.AddSingleton<BehaviorGalleryViewModel>();
            builder.Services.AddSingleton<BehaviorSampleViewModel>();
            builder.Services.AddSingleton<ColorSamplesViewModel>();
            builder.Services.AddSingleton<ColorSampleViewModel>();
            builder.Services.AddSingleton<SolidColorBrushViewModel>();
            builder.Services.AddSingleton<ThemeColorsViewModel>();
            builder.Services.AddSingleton<ControlsGalleryViewModel>();
            builder.Services.AddSingleton<ControlsSampleViewModel>();
            builder.Services.AddSingleton<ConverterGalleryViewModel>();
            builder.Services.AddSingleton<ConverterSampleViewModel>();
            builder.Services.AddSingleton<CurrencyCollectionViewModel>();
            builder.Services.AddSingleton<OrientationGalleryViewModel>();
            builder.Services.AddSingleton<PersonalInformationViewModel>();
            builder.Services.AddTransient<SecureEntryViewModel>();
            builder.Services.AddTransient<ShellSampleViewModel>();
            builder.Services.AddSingleton<ToolkitGalleryViewModel>();



            #region Controls samples
            // Routing.RegisterRoute(nameof(ExpanderSample), typeof(ExpanderSample));
            //builder.Services.AddTransientWithShellRoute<CollectionViewSample, PersonalInformationViewModel>();
            //builder.Services.AddTransientWithShellRoute<SecureEntryPage, SecureEntryViewModel>();
            //builder.Services.AddTransientWithShellRoute<ExtendedInputElementsSample, ControlsSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<MarqueSample, ControlsSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<RollerViewSample, ControlsSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<TabViewSample1, ControlsSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<TabViewSample2, ControlsSampleViewModel>();
            #endregion Controls samples

            //#region converters
            // DependencyInjectionExtensions.RegisterShellRoute<DebuggerAttachedConverterPage>();

            // builder.Services.AddTransientWithShellRoute<ConverterSamplePage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<BindToFuncConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<BoolToObjectConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<ColorsConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<CompareConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<CryptographyConverterSamplePage, ConverterSampleViewModel>();
            //// Routing.RegisterRoute(nameof(DateToStringConverterPage), typeof(DateToStringConverterPage));
            //builder.Services.AddTransientWithShellRoute<DateToStringConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<DoubleToIntConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<RoundAnyConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<GeneralRoundConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<GeneralRoundConverterPage2, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<GeneralRoundConverterPage3, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<IndexToArrayItemConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<InvertBooleanConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<EnumToBoolConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<EnumToIntConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<IsEqualConveterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<IsNotEqualConveterPage, ConverterSampleViewModel>();
            //Routing.RegisterRoute(nameof(ListItemToStringConverterPage), typeof(ListItemToStringConverterPage));
            //builder.Services.AddTransientWithShellRoute<MathExpressionConverterPage, ConverterSampleViewModel>();
            //builder.Services.AddTransientWithShellRoute<MultiMathExpressionConverterPage, ConverterSampleViewModel>();
            //#endregion converters




            //Routing.RegisterRoute(nameof(DeviceDisplayInfoPage), typeof(DeviceDisplayInfoPage));
            //Routing.RegisterRoute(nameof(DeviceOrientationServicePage), typeof(DeviceOrientationServicePage));
            //Routing.RegisterRoute(nameof(DeviceOrientationPluginPage), typeof(DeviceOrientationPluginPage));
            //Routing.RegisterRoute(nameof(DisplayOrientationExample), typeof(DisplayOrientationExample));

            //Routing.RegisterRoute(nameof(OrientationExample), typeof(OrientationExample));
            //Routing.RegisterRoute(nameof(OrientationMixedExample), typeof(OrientationMixedExample));
            //Routing.RegisterRoute(nameof(PageOrientationExample), typeof(PageOrientationExample));
            //Routing.RegisterRoute(nameof(ViewOrientationExample), typeof(ViewOrientationExample));

            //builder.Services.AddTransientWithShellRoute<GeneralRoundConverterPage, ConverterSampleViewModel>();
            // builder.Services.AddTransient<IsEqualConveterPage>();

        }
        private static void RegisterDependencies(in MauiAppBuilder builder)
        {
            builder.Services.AddSingleton<IBiometric>(provider => BiometricAuthenticationService.Default);

            // Register WindowCreator as well, if needed
            builder.Services.AddSingleton<IWindowCreator, WindowCreator>();
            builder.Services.AddSingleton<ICloudService, Services.SQLiteAsyncService>();
            // builder.Services.AddSingleton<Services.DataCreatorService>();
            builder.Services.AddSingleton<IPreferences, Services.PreferencesService>();

            builder.Services.AddSingleton<DataSeedingService>();
            builder.Services.AddSingleton<LibraryTen.Services.DeviceOrientationService>();
            // builder.Services.AddSingleton<LibraryTen.Core.DeviceOrientation>();
        }

        private static void RegisterEssentials(in IServiceCollection services)
        {
            services.AddSingleton<IDeviceDisplay>(DeviceDisplay.Current);
            services.AddSingleton<IDeviceInfo>(DeviceInfo.Current);
            services.AddSingleton<IFileSaver>(FileSaver.Default);
            services.AddSingleton<IFileSystem>(FileSystem.Current);
            services.AddSingleton<IFolderPicker>(FolderPicker.Default);
            services.AddSingleton<IBadge>(Badge.Default);
            services.AddKeyedSingleton<ISpeechToText, SpeechToTextImplementation>("Online");
            services.AddKeyedSingleton<ISpeechToText, OfflineSpeechToTextImplementation>("Offline");
            services.AddSingleton<ITextToSpeech>(TextToSpeech.Default);
        }
    }
}
