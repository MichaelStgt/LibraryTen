// #if WINDOWS

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Platform;
    using Microsoft.UI.Xaml.Controls;
    using Microsoft.UI.Xaml.Controls.Primitives;

    /// <summary>
    /// Defines the <see cref="BottomSheet" />.
    /// Based on:
    /// https://github.com/VladislavAntonyuk/MauiSamples/blob/main/BottomSheet/Platforms/Windows/PageExtensions.cs
    /// </summary>
    public partial class BottomSheet //: ContentView
    {
        #region Fields

        /// <summary>
        /// Defines the PlatformView.
        /// </summary>
        internal Popup? PlatformView;

        #endregion

        #region Methods

        /// <summary>
        /// The Close.
        /// </summary>
        public void Close()
        {
            this.PlatformView?.IsOpen = false;
            this.IsOpen = false;
        }

        /// <summary>
        /// The ShowBottomSheet.
        /// </summary>
        /// <param name="page">The page<see cref="Microsoft.Maui.Controls.Page"/>.</param>
        /// <param name="content">The content<see cref="IView"/>.</param>
        /// <param name="dimDismiss">The dimDismiss<see cref="bool"/>.</param>
        /// <returns>The <see cref="Task{Popup}"/>.</returns>
        public Task<Popup> ShowBottomSheet(Microsoft.Maui.Controls.Page page, IView content, bool dimDismiss)
        {
            // var contentContext = content.Handler?.MauiContext ?? throw new Exception("MauiContext is null");
            var mauiContext = page.Handler?.MauiContext ?? throw new Exception("MauiContext is null");
            Microsoft.UI.Xaml.Window popupParent = mauiContext.GetPlatformWindow();
            Microsoft.UI.Xaml.FrameworkElement? platformContent = content.ToPlatform(mauiContext);

            if (platformContent is ScrollViewer scrollViewer)
            {
                page.Window.SizeChanged += (sender, e) =>
                {
                    scrollViewer.Height = page.Window.Height / 2;
                    scrollViewer.Width = page.Window.Width;
                };

                scrollViewer.Height = page.Window.Height / 2;
                scrollViewer.Width = page.Window.Width;
            }

            this.PlatformView = new Popup
            {
                XamlRoot = page.ToPlatform(mauiContext).XamlRoot,
                // Child = platformContent,
                Child = content?.ToPlatform(mauiContext),
                LightDismissOverlayMode = dimDismiss ? LightDismissOverlayMode.On : LightDismissOverlayMode.Off,
                IsLightDismissEnabled = dimDismiss,
                IsOpen = true,
            };
            this.PlatformView.Closed += (sender, e) =>
            {
                this.IsOpen = false;
            };

            if (content != null)
            {
                // Do not change the Sequence of the following code as the measuring should only be done after
                // the dialog is created
                Size currentSize = content.Measure(double.IsNaN(platformContent.Width) ? popupParent.Bounds.Width : platformContent.Width, double.IsNaN(platformContent.Height) ? popupParent.Bounds.Height : platformContent.Height);
                content.InvalidateMeasure();

                // Windows.Foundation.Size dialogSize = new Windows.Foundation.Size { Width = double.IsNaN(dialog.Width) ? popupParent.Bounds.Width : dialog.Width, Height = double.IsNaN(dialog.Height) ? popupParent.Bounds.Height : dialog.Height };
                Windows.Foundation.Size dialogSize = new Windows.Foundation.Size { Width = double.IsNaN(this.PlatformView.Width) ? popupParent.Bounds.Width : this.PlatformView.Width, Height = double.IsNaN(this.PlatformView.Height) ? popupParent.Bounds.Height : this.PlatformView.Height };

                // The following code is only valid for this BottomSheet control
                // If reusing it, we need to use some more Brain Schmalz

                switch (content.HorizontalLayoutAlignment)
                {
                    case Microsoft.Maui.Primitives.LayoutAlignment.Fill:
                        platformContent.Width = dialogSize.Width;
                        this.PlatformView.HorizontalOffset = 0;
                        break;
                    case Microsoft.Maui.Primitives.LayoutAlignment.Start:
                        this.PlatformView.HorizontalOffset = 0;
                        break;
                    case Microsoft.Maui.Primitives.LayoutAlignment.Center:
                        this.PlatformView.HorizontalOffset = (dialogSize.Width / 2) - (currentSize.Width / 2);
                        break;
                    case Microsoft.Maui.Primitives.LayoutAlignment.End:
                        this.PlatformView.HorizontalOffset = dialogSize.Width - currentSize.Width;
                        break;
                    default:
                        break;
                }

                this.PlatformView.VerticalOffset = dialogSize.Height - currentSize.Height;
            }
            return Task.FromResult(this.PlatformView); // dialog;
        }

        internal void SetScrollViewSize(View content, Popup dialog)
        {
            if (content is Microsoft.Maui.Controls.ScrollView sv)
            {
                switch (sv.Orientation)
                {
                    case ScrollOrientation.Vertical:
                        sv.HeightRequest = dialog.Height / 2;
                        break;
                    case ScrollOrientation.Horizontal:
                        // sv.HeightRequest = page.Window.Height / 2;
                        sv.WidthRequest = dialog.Width;
                        break;
                    case ScrollOrientation.Both:
                        sv.HeightRequest = dialog.Height / 2;
                        sv.WidthRequest = dialog.Width;
                        break;
                    case ScrollOrientation.Neither:

                        break;
                    default:
                        break;
                }
            }
        }
        #endregion
    }
}

// #endif