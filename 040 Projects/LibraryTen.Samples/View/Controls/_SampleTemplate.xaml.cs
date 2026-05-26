namespace LibraryTen.Samples.View
{
    [Attributes.SampleInfo("_Sample Template", "Welcome to .NET MAUI Sample Template...!")]
    public partial class SampleTemplate : ContentPage
    {
        public SampleTemplate(ControlsSampleViewModel viewModel)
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
    }
}