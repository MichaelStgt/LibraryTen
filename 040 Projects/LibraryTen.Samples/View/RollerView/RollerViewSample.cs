namespace LibraryTen.Samples.View
{
    using LibraryTen.Controls;

    /// <summary>
    /// The roller view sample.
    /// </summary>
    [Attributes.SampleInfo("Roller View Sample", "Roller View Sample...")]
    public class RollerViewSample : ContentPage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RollerViewSample"/> class.
        /// </summary>
        public RollerViewSample()
        {
            var years = Enumerable.Range(1980, 60).ToList();

            var roller = new RollerView
            {
                ItemsSource = years,
                ItemFontSize = 10,
                ItemTextColor = Colors.White,
                SelectedItem = 2025,
                ItemBackgroundColor = Colors.Black,
                SelectionBackgroundColor = Colors.Blue,
                // WidthRequest = 160,
                HeightRequest = 160,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                // EnableItemAutoExpansion = true,
            };

            roller.SelectedItem = 2023; // Set the default selected item

            var label = new Label
            {
                FontSize = 18,
                HorizontalOptions = LayoutOptions.Center,
            };

            var informationLabel = new Label
            {
                Text = "Selected Year:",
                FontSize = 18,
                HorizontalOptions = LayoutOptions.Center,
            };

            label.SetBinding(Label.TextProperty, new Binding("SelectedItem", source: roller));

            StackLayout sl = new StackLayout
            {
                Children = { new Label { TextColor = Colors.Red, Text = "Select a Year:", FontSize = 18, HorizontalOptions = LayoutOptions.Center }, roller, informationLabel, label },
            };
            sl.HorizontalOptions = LayoutOptions.Center;
            this.Content = sl;

            //sl.CollectionChildren  = { new Label { Text = "Select a Year:", FontSize = 18, HorizontalOptions = LayoutOptions.Center }, roller, informationLabel, TabItemLabel };
            //Content = new StackLayout
            //{
            //    CollectionChildren = { new Label { Text = "Select a Year:", FontSize = 18, HorizontalOptions = LayoutOptions.Center }, roller, informationLabel, TabItemLabel }
            //};
        }
    }
}
