namespace LibraryTen.Samples.View
{
    [Attributes.SampleInfo("Enum Picker Sample", "Welcome to .NET MAUI Enum Picker Sample...!")]
    public partial class EnumPickerSample : ContentPage
    {
        public EnumPickerSample(ControlsSampleViewModel viewModel)
        {
            this.InitializeComponent();
            // var x = this.GetParentWindow();
            this.BindingContext = this.ViewModel = viewModel;
            this.ViewModel.Title = "Enum Picker Sample";
        }

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public ControlsSampleViewModel ViewModel
        {
            get; set;
        }

        private void OnChangeEnumPickerTest5Clicked(object sender, EventArgs e)
        {
            this.EnumPickerTest5.UseDisplayOrder = !this.EnumPickerTest5.UseDisplayOrder;

        }
    }
}