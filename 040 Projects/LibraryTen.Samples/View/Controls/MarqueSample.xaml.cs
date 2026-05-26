namespace LibraryTen.Samples.View
{
    [Attributes.SampleInfo("Marque Sample", "Welcome to .NET MAUI Marque Sample...!")]
    public partial class MarqueSample : ContentPage
    {
        public MarqueSample(ControlsSampleViewModel viewModel)
        {
            this.InitializeComponent();
            // var x = this.GetParentWindow();
            this.BindingContext = this.ViewModel = viewModel;
            this.ViewModel.Title = "Marque Sample";
        }

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public ControlsSampleViewModel ViewModel
        {
            get; set;
        }

        private void StartButton_Clicked(object sender, EventArgs e)
        {
            this.MarqueeContainerTest.IsRunning = true;
            this.MarqueeViewTest.IsRunning = true;
            this.MarqueeViewTest3.IsRunning = true;
        }

        private void StopButton_Clicked(object sender, EventArgs e)
        {
            this.MarqueeContainerTest.IsRunning = false;
            this.MarqueeViewTest.IsRunning = false;
            this.MarqueeViewTest3.IsRunning = false;
        }
    }
}