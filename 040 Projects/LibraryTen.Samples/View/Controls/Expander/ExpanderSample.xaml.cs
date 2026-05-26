namespace LibraryTen.Samples.View
{
    [Attributes.SampleInfo("Expander Sample", "Welcome to .NET MAUI Expander Input Elements Sample...!")]
    public partial class ExpanderSample : ContentPage
    {
        public ExpanderSample(ControlsSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = this.ViewModel = viewModel;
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