namespace LibraryTen.Samples.View
{
    [Attributes.SampleInfo("TemplatedContentView Sample", "Welcome to .NET MAUI Templated Content View Sample...!")]
    public partial class TemplatedContentViewPage : ContentPage
    {
        public TemplatedContentViewPage(ControlsSampleViewModel viewModel)
        {
            this.InitializeComponent();
            // var x = this.GetParentWindow();
            this.BindingContext = this.ViewModel = viewModel;
            // var x = this.GetParentWindow();
        }

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public ControlsSampleViewModel ViewModel
        {
            get; set;
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            if (this.ViewModel.SelectedPaymentState == PaymentState.Open)
            {
                this.ViewModel.SelectedPaymentState = PaymentState.Pending;
                return;
            }

            if (this.ViewModel.SelectedPaymentState == PaymentState.Pending)
            {
                this.ViewModel.SelectedPaymentState = PaymentState.Paid;
                return;
            }
            if (this.ViewModel.SelectedPaymentState == PaymentState.Paid)
            {
                this.ViewModel.SelectedPaymentState = PaymentState.Open;
                return;
            }
            else
            {
                this.ViewModel.SelectedPaymentState = PaymentState.Open;
            }
        }
    }
}