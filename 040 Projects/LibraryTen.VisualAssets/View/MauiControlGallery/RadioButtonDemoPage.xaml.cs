namespace LibraryTen.VisualAssets.View
{
    /// <summary>
    /// The radio button demo page.
    /// </summary>
    public partial class RadioButtonDemoPage : ContentPage
    {
        public MauiControlSamplesViewModel? ViewModel
        {
            get; set;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RadioButtonDemoPage"/> class.
        /// </summary>
        public RadioButtonDemoPage()
        {
            this.InitializeComponent();
            this.ViewModel = new MauiControlSamplesViewModel();
            this.BindingContext = this.ViewModel;
        }

        /// <summary>
        /// On colors radio button checked changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        void OnColorsRadioButtonCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            RadioButton? button = sender as RadioButton;
            if (button != null)
            {
                colorLabel.Text = $"You have chosen: {button.Content}";
            }
        }

        /// <summary>
        /// On fruits radio button checked changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        void OnFruitsRadioButtonCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            RadioButton? button = sender as RadioButton;
            if (button != null)
            {
                fruitLabel.Text = $"You have chosen: {button.Content}";
            }
        }
    }
}
