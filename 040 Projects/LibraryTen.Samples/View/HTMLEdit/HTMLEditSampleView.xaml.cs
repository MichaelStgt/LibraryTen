namespace LibraryTen.Samples.View;

using LibraryTen.Controls;

public partial class HTMLEditSampleView : ContentPage
{
    private async void OnInvokeJSMethodButtonClicked(object sender, EventArgs e)
    {
        string statusResult = string.Empty;
        double x = 123d;
        double y = 321d;

        ComputationResult? result = await htmlEditor.hybridWebView.InvokeJavaScriptAsync<ComputationResult>(
            "AddNumbers", // JavaScript method name
            HybridSampleJSContext.Default.ComputationResult, // JSON serialization info for return type
            [x, y], // Parameter values
            [HybridSampleJSContext.Default.Double, HybridSampleJSContext.Default.Double]); // JSON serialization info for each parameter

        if (result is null)
            statusResult += Environment.NewLine + $"Received no result for operation with {x} and {y}.";
        else
            statusResult += Environment.NewLine + $"Called operation {result.operationName} with {x} and {y} to receive {result.result}.";

        Dispatcher.Dispatch(() => TextOutput.Text += statusResult);
    }

    private async void OnInvokeAsyncJSMethodButtonClicked(object sender, EventArgs e)
    {
        string statusResult = string.Empty;

        Dictionary<string, string>? asyncResult = await htmlEditor.hybridWebView.InvokeJavaScriptAsync<Dictionary<string, string>>(
            "EvaluateMeWithParamsAndAsyncReturn", // JavaScript method name
            HybridSampleJSContext.Default.DictionaryStringString, // JSON serialization info for return type
            ["new_key", "new_value"], // Parameter values
            [HybridSampleJSContext.Default.String, HybridSampleJSContext.Default.String]); // JSON serialization info for each parameter

        if (asyncResult is null)
            statusResult += Environment.NewLine + $"Received no result for operation.";
        else
            statusResult += Environment.NewLine + $"Received result from JavaScript method: {string.Join(",", asyncResult)}";

        Dispatcher.Dispatch(() => TextOutput.Text += statusResult);
    }

    private string htmlText = string.Empty;

    public string Text
    {
        get => this.htmlText;
        set
        {
            if (this.htmlText != value)
            {
                this.htmlText = value;
                this.OnPropertyChanged(nameof(this.Text));
            }
        }
    }

    public HTMLEditSampleView()
    {

        this.InitializeComponent();
        this.BindingContext = this;
        this.Text = "This should be the Initial content";
        // this.htmlEditor.EvaluateJavaScriptAsync($"SetInitialContent('TextAreaContent', 'Right after we set the binding context')");
    }

    //private async void SetInitialContentButton_Clicked(object sender, EventArgs e)
    //{
    //    await this.htmlEditor.EvaluateJavaScriptAsync($"SetInitialContent('TextAreaContent', '{this.Text}')");
    //}

    private void DummyButton_Clicked(object sender, EventArgs e)
    {
        this.Text = "Another try";
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        this.htmlEditor.ApplyFormat("bold");
        this.htmlEditor.ApplyFormat("italic");
        this.htmlEditor.ApplyFormat("blabliblu");
    }
}