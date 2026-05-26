namespace LibraryTen.Samples.View
{
    [Attributes.SampleInfo("Theme Colors Demo Page", "Create Theme Colors the easy way")]
    public partial class ThemeColorsPage : ContentPage
    {
        public ThemeColorsPage(ThemeColorsViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = this.ViewModel = viewModel;
        }

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public ThemeColorsViewModel ViewModel
        {
            get; set;
        }
    }
}