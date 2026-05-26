namespace LibraryTen.VisualAssets
{
    public partial class App : Application
    {
        public App()
        {

            this.InitializeComponent();
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                Debug.WriteLine(e.ExceptionObject.ToString());
            };


        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
#if WINDOWS
            Window w = new MainWindow(new AppShell());
            return w;
#else
            return new Window(new AppShell());
#endif

        }
    }
}