// #if ANDROID

namespace LibraryTen.Controls
{
    using Google.Android.Material.BottomSheet;
    using Microsoft.Maui;
    using Microsoft.Maui.Platform;

    /// <summary>
    /// Defines the <see cref="BottomSheet" />.
    /// Based on:
    /// https://github.com/VladislavAntonyuk/MauiSamples/blob/main/BottomSheet/Platforms/Windows/PageExtensions.cs
    /// </summary>
    public partial class BottomSheet // : ContentView
    {
        #region Fields

        /// <summary>
        /// Defines the PlatformView.
        /// </summary>
        internal BottomSheetDialog? PlatformView;

        #endregion

        #region Methods

        /// <summary>
        /// The Close.
        /// </summary>
        public void Close()
        {
            this.PlatformView?.Dismiss();
            this.IsOpen = false;
        }

        /// <summary>
        /// The ShowBottomSheet.
        /// </summary>
        /// <param name="page">The page<see cref="Microsoft.Maui.Controls.Page"/>.</param>
        /// <param name="content">The content<see cref="IView"/>.</param>
        /// <param name="dismiss">The dismiss<see cref="bool"/>.</param>
        /// <returns>The <see cref="Task{BottomSheetDialog}"/>.</returns>
        public Task<BottomSheetDialog> ShowBottomSheet(Microsoft.Maui.Controls.Page page, IView content, bool dismiss)
        {
            var mauiContext = page.Handler?.MauiContext ?? throw new Exception("MauiContext is null");
            var platformView = content?.ToPlatform(mauiContext) ?? throw new Exception("MauiContext is null");

            this.PlatformView = new BottomSheetDialog(Platform.CurrentActivity?.Window?.DecorView.FindViewById(Android.Resource.Id.Content)?.Context ?? throw new InvalidOperationException("Context is null"));
            this.PlatformView.SetContentView(platformView);
            this.PlatformView.Behavior.Hideable = dismiss;
            this.PlatformView.Behavior.FitToContents = true;
            this.PlatformView.DismissEvent += (sender, e) => this.IsOpen = false;
            this.PlatformView.Show();
            return Task.FromResult(this.PlatformView);

            //var container = content.ToPlatform(mauiContext);

            //// var xcontent = content.ToPlatform(page.Handler?.MauiContext ?? throw new Exception("MauiContext is null"));
            //var y = new Google.Android.Material.SideSheet.SideSheetDialog(Platform.CurrentActivity?.Window?.DecorView.FindViewById(Android.Resource.Id.Content)?.Context ?? throw new InvalidOperationException("Context is null"));
            //var popOver = new Android.Views.View(Platform.CurrentActivity?.Window?.DecorView.FindViewById(Android.Resource.Id.Content)?.Context ?? throw new InvalidOperationException("Context is null"));

            //y.SetContentView(new Label { VerticalOptions = LayoutOptions.Start, TextColor = Colors.Red, Text = "I am the content of the sideSheetDialog" }.ToPlatform(page.Handler?.MauiContext ?? throw new Exception("MauiContext is null")));
            //// checkBox.Behavior.Hideable = dismiss;
            //// checkBox.Behavior.FitToContents = true;
            //y.Show();
            //return null;
        }

        #endregion
    }
}

// #endif