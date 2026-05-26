namespace LibraryTen.Samples.View
{
    public partial class zBindSample1 : ContentPage// , IShellNavigationTarget
    {
        /// <summary>
        /// Gets the view model.
        /// </summary>
        /// <value>A ConverterSampleViewModel</value>
        public ConverterSampleViewModel ViewModel => this.BindingContext as ConverterSampleViewModel ?? throw new NullReferenceException();


        public zBindSample1(ConverterSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
        }
    }
}