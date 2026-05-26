namespace LibraryTen.Samples.View
{
    [Attributes.SampleInfo("Behavior Template", "This is the Template to copy from for all new Behavior Samples!")]
    public partial class BehaviorTemplate : ContentPage
    {
        public BehaviorTemplate(BehaviorSampleViewModel viewModel)
        {
            this.InitializeComponent();
            // var x = this.GetParentWindow();
            this.BindingContext = this.ViewModel = viewModel;
            this.ViewModel.Title = "Behavior Template";
            // var x = this.GetParentWindow();
        }

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public BehaviorSampleViewModel ViewModel
        {
            get; set;
        }
    }
}