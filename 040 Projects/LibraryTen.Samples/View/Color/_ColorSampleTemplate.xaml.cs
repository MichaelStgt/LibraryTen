namespace LibraryTen.Samples.View
{
    [Attributes.SampleInfo("Color Sample Template", "Color Sample Template...!")]
    public partial class ColorSampleTemplate : ContentPage
    {
        public ColorSampleTemplate(ColorSampleViewModel viewModel)
        {
            this.InitializeComponent();
            // var x = this.GetParentWindow();
            this.BindingContext = this.ViewModel = viewModel;
            this.ViewModel.Title = "Color Sample Template";
        }

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public ColorSampleViewModel ViewModel
        {
            get; set;
        }
    }
}