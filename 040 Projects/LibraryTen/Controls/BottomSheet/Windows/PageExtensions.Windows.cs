// <copyright file="PageExtensions.Windows.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#if WINDOWS
namespace LibraryTen.Controls
{
    using Window = Microsoft.UI.Xaml.Window;

    public static partial class PageExtensions
    {
        //public static Window GetPlatformWindow(this IMauiContext mauiContext)
        //{
        //    return mauiContext.Services.GetRequiredService<Window>();
        //}

        public static void CloseBottomSheet(this BottomSheet bottomSheet)
        {
            bottomSheet.Close();
        }

        // public static async Task<object?> ShowBottomSheet(this Microsoft.Maui.Controls.Page page, IView bottomSheetContent, bool dimDismiss, Microsoft.Maui.Controls.View anchor = null, IView? Containingpage = null)
        // {
        //    var mauiContext = page.Handler?.MauiContext ?? throw new Exception("MauiContext is null");

        // Microsoft.UI.Xaml.FrameworkElement content = bottomSheetContent.ToPlatform(mauiContext);
        //    content.Measure(new Windows.Foundation.Size(page.Window.Width, page.Window.Height));
        //    content.InvalidateMeasure();
        //    var checkBox = content.ActualHeight;

        // if (content is ScrollViewer scrollViewer)
        //    {
        //        page.Window.SizeChanged += (sender, e) =>
        //        {
        //            scrollViewer.Height = page.Window.Height / 2;
        //            scrollViewer.Width = page.Window.Width;
        //        };

        // scrollViewer.Height = page.Window.Height / 2;
        //        scrollViewer.Width = page.Window.Width;
        //    }

        // // if (content is WrapperView wv)
        //    // {
        //    //    page.Window.SizeChanged += (sender, e) =>
        //    //    {
        //    //        wv.Height = page.Window.Height - wv.ActualHeight;
        //    //        // wv.Height = page.Window.Height / 2;
        //    //        wv.Width = page.Window.Width;
        //    //    };
        //    //    wv.InvalidateMeasure();
        //    //    Debug.WriteLine(wv.ActualHeight);
        //    //    // wv.Height = page.Window.Height -wv.ActualHeight;
        //    //    // wv.Width = page.Window.Width;
        //    // }

        // var popupParent = mauiContext.GetPlatformWindow();

        // Microsoft.UI.Xaml.Controls.Primitives.Popup dialog = new Popup
        //    {
        //        XamlRoot = page.ToPlatform(mauiContext).XamlRoot,
        //        Child = content,
        //        LightDismissOverlayMode = dimDismiss ? LightDismissOverlayMode.On : LightDismissOverlayMode.Off,
        //        IsLightDismissEnabled = dimDismiss,
        //        // PlacementTarget = Containingpage?.ToPlatform(mauiContext) as FrameworkElement,
        //        DesiredPlacement = /*PopupPlacementMode.Top ||*/ PopupPlacementMode.Right,
        //        // PlacementTarget = popupParent.Content as FrameworkElement,
        //        // VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center,
        //        // HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Center,
        //        IsOpen = true,
        //        // HorizontalOffset = 100,
        //        // VerticalOffset = page.Window.Height / 2,
        //    };

        // // dialog.InvalidateMeasure();

        // // dialog.Measure(new Windows.Foundation.Size(page.Window.Width, page.Window.Height));
        //    // dialog.VerticalOffset = page.Window.Height / 2;

        // // dialog.VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center;
        //    // dialog.HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Center;
        //    // dialog.SetSize(bottomSheetContent, mauiContext);
        //    // dialog.SetSize(bottomSheetContent, mauiContext);
        //    Size currentSize = new Size();
        //    currentSize = bottomSheetContent.Measure(double.IsNaN(content.Width) ? popupParent.Bounds.Width : content.Width, double.IsNaN(content.Height) ? popupParent.Bounds.Height : content.Height);
        //    dialog.VerticalOffset = page.Window.Height - currentSize.Height;
        //    return dialog;
        // }


    }
}
#endif