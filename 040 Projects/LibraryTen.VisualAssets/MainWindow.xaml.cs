namespace LibraryTen.VisualAssets
{
    public partial class MainWindow : Window
    {
        public MainWindow(Page page)
        {
            this.InitializeComponent();
            this.Page = page;
            //Page = new ContentPage()
            //{
            //	Content = new VerticalStackLayout
            //	{
            //		Children = {
            //			new Label { HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center, Text = "Welcome to .NET MAUI!"
            //			}
            //		}
            //	}
            //};
        }
    }
}