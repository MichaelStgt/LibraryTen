namespace LibraryTen.Samples.View
{
    [Attributes.SampleInfo("Event to Command Behavior", "The EventToCommandBehavior is a behavior that allows the user to invoke an ICommand through an event. It is designed to associate Commands to events exposed by controls that were not designed to support Commands. It allows you to map any arbitrary event on a control to a Command.")]
    public partial class EventToCommandPage : ContentPage
    {
        public EventToCommandPage(BehaviorSampleViewModel viewModel)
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