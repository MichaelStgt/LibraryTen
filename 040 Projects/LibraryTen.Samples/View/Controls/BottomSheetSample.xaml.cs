namespace LibraryTen.Samples.View
{
    [Attributes.SampleInfo("Bottom Sheet Sample", "Welcome to .NET MAUI Bottom Sheet Sample...!")]
    public partial class BottomSheetSample : ContentPage
    {
        public BottomSheetSample(ControlsSampleViewModel viewModel)
        {
            this.InitializeComponent();
            // var x = this.GetParentWindow();
            this.BindingContext = this.ViewModel = viewModel;
            this.ViewModel.Title = "Bottom Sheet Sample";
            // var x = this.GetParentWindow();
        }

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public ControlsSampleViewModel ViewModel
        {
            get; set;
        }

        /// <summary>
        /// The DefaultButton_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void DefaultButton_Clicked(object sender, EventArgs e)
        {
            this.TempBottomSheet.IsOpen = !this.TempBottomSheet.IsOpen;
        }

        private void CloseButton_Clicked(object sender, EventArgs e)
        {
            this.TempBottomSheet.IsOpen = false;
        }


    }
}