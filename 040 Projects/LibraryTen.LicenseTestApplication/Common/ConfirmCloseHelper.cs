#if WINDOWS
using Microsoft.Maui.Controls;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;

namespace Library.LicenseTestApplication.Common
{
    using Microsoft.UI.Windowing;
    using Windows.Foundation;
    using WinRT.Interop;

    public static class ConfirmCloseHelper
    {
        public static void Attach(ContentPage page, string title = "Confirm Exit", string message = "Do you really want to close this app?", string okText = "OK", string cancelText = "Cancel")
        {
            if (page == null)
                return;

            var window = page.GetParentWindow();

            if (window?.Handler?.PlatformView is Microsoft.UI.Xaml.Window nativeWindow)
            {
                var hwnd = WindowNative.GetWindowHandle(nativeWindow);
                // Get AppWindow from HWND
                var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);
                var appWindow = AppWindow.GetFromWindowId(windowId);
                // var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(Microsoft.UI.Win32Interop.GetWindowIdFromWindow(nativeWindow));

                // EventHandler<Microsoft.UI.Windowing.AppWindowClosingEventArgs> handler = null;
                TypedEventHandler<AppWindow, AppWindowClosingEventArgs> handler = null;
                handler = (s, e) =>
                {
                    e.Cancel = true;

                    appWindow.DispatcherQueue.TryEnqueue(async () =>
                    {
                        bool result = await page.DisplayAlert(title, message, okText, cancelText);
                        if (result)
                        {
                            appWindow.Closing -= handler;
                            Application.Current.Quit();
                        }
                    });
                };

                appWindow.Closing += handler;
            }
        }

        /// <summary>
        /// Attaches a confirmation dialog to the AppWindow closing event.
        /// </summary>
        /// <param name="appWindow">The target AppWindow</param>
        /// <param name="title">Dialog title</param>
        /// <param name="message">Dialog message</param>
        /// <param name="okText">OK button text</param>
        /// <param name="cancelText">Cancel button text</param>
        public static void Attach(AppWindow appWindow, string title = "Confirm Exit", string message = "Do you really want to close this app?", string okText = "OK", string cancelText = "Cancel")
        {
            if (appWindow == null)
            {
                return;
            }

            // EventHandler<AppWindowClosingEventArgs> handler = null;
            TypedEventHandler<AppWindow, AppWindowClosingEventArgs> handler = null;
            handler = (s, e) =>
            {
                // Prevent the window from closing immediately
                e.Cancel = true;

                // Dispatch async to show a MAUI dialog
                // _ = appWindow.DispatcherQueue.TryEnqueue(async () =>
                _ = appWindow.DispatcherQueue.TryEnqueue(async () =>
                {
                    bool result = await Application.Current.MainPage.DisplayAlert(title, message, okText, cancelText);

                    if (result)
                    {
                        // Remove handler to avoid loop and quit the app
                        appWindow.Closing -= handler;
                        Application.Current.Quit();
                    }
                    // else: do nothing, leave e.Cancel = true
                });
            };

            appWindow.Closing += handler;
        }
    }
}
#endif




