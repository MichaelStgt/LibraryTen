// <copyright file="CustomEntryHandler.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Handler
{
    // using Microsoft.Maui.Controls.Platform;
    using Microsoft.Maui.Handlers;
    using Microsoft.Maui.Platform;
#if ANDROID
    // using AndroidX.AppCompat.Widget;
    using Android.Widget;
    using LibraryTen.Handler;
#elif WINDOWS
    using Microsoft.Maui.Graphics;
    using LibraryTen.Handler;
#endif

#if ANDROID
    using Microsoft.Maui.Controls.Compatibility.Platform.Android;
#endif
    //using Microsoft.Maui.Platform;
    //using Microsoft.UI.Xaml.Controls;


    /// <summary>
    /// The custom entry Handler.
    /// </summary>
    [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.17763")]
    [System.Runtime.Versioning.SupportedOSPlatform("android21.0")]
    [System.Runtime.Versioning.SupportedOSPlatform("ios13.0")]
    [System.Runtime.Versioning.SupportedOSPlatform("maccatalyst15.0")]
    public class CustomEntryHandler : EntryHandler, IElementHandler, ICustomInputElementHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomEntryHandler"/> class.
        /// </summary>
        public CustomEntryHandler()
        {
            Microsoft.Maui.Handlers.EntryHandler.Mapper
                //.ReplaceMapping<IEntry, Microsoft.Maui.Handlers.IEntryHandler>("UpdateBackground", (handler, view) =>
                .PrependToMapping<IEntry, Microsoft.Maui.Handlers.IEntryHandler>("UpdateBackground", (handler, view) =>
            {
#if WINDOWS
                // Look at the CustomTimePickerHandler for a sample how to change the ResourceKeys on Windows
                Entry e = (Entry)handler.VirtualView;

                if (e != null && RemoveBorder)
                {
                    SetBorder(handler, e);
                    /* Leave this in as a Sample just in case we would need to change something
                     * with the Background on Windows. But its better to use the Standard
                     * and apply a Style setting the Background to the Entry and other Input Controls
                     * instead of doing this here 
                     * 
                    //e.PropertyChanged += (s, args) =>
                    //{
                    //    if (args.PropertyName == nameof(e.BackgroundColor)
                    //        || args.PropertyName == nameof(e.Background))
                    //    {
                    //        UpdateBackground(Handler, e);
                    //    }
                    //};
                    */
                }

                static void SetBorder(IEntryHandler handler, Entry e)
                {
                    if (handler.PlatformView is Microsoft.UI.Xaml.Controls.TextBox tb)
                    {
                        tb.BorderThickness = default;
                        tb.CornerRadius = default;
                        tb.BorderBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Colors.Transparent.ToWindowsColor());
                    }
                }

                /*
                //static void ApplyBackground(Microsoft.UI.Xaml.Controls.TextBox tb, Color color)
                //{
                //    tb.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush { Color = color.ToWindowsColor() };
                //}

                //static void UpdateBackground(IEntryHandler Handler, Entry e)
                //{
                //    if (e.Background is Microsoft.Maui.Controls.Brush b)
                //    {
                //        Handler.PlatformView.Background = b.ToBrush();
                //        //Microsoft.Maui.Controls.Brush brush = scb;
                //        //Microsoft.UI.Xaml.Media.Brush popOver = brush.ToBrush();

                //        //ApplyBackground(Handler.PlatformView, scb.Color);
                //    }

                //    if (e.Background is SolidColorBrush scb && scb.Color != default)
                //    {
                //        Microsoft.Maui.Controls.Brush brush = scb;
                //        Microsoft.UI.Xaml.Media.Brush popOver = brush.ToBrush();

                //        ApplyBackground(Handler.PlatformView, scb.Color);
                //    }
                //    else
                //    {
                //        if (e.BackgroundColor is Color c && c != default)
                //        {
                //            ApplyBackground(Handler.PlatformView, c);
                //            return;
                //        }

                //        ApplyBackground(Handler.PlatformView, Colors.Transparent);
                //    }

                //}
                */
#endif
#if ANDROID
                Entry e = (Entry)handler.VirtualView;
                UpdateBackground(handler, e);

                e.PropertyChanged += (s, args) =>
                {
                    if ((args.PropertyName == nameof(e.BackgroundColor)
                        || args.PropertyName == nameof(e.Background))
                        )
                    {
                        UpdateBackground(handler, e);
                    }
                };
                return;

                static void UpdateBackground(IEntryHandler handler, Entry e)
                {
                    // If the background is set via a Visual State Manager, we should not override the background when the control is focused, as this will prevent the Visual State Manager to apply the correct background for the focused state and the user will not see any visual feedback when the control is focused, which is a bad user experience. So we check if the control is focused and if it is, we do not apply the background, so the Visual State Manager can do its work.
                    //if (e.IsFocused == true)
                    //{
                    //    return;
                    //}

                    if (e.Background is SolidColorBrush scb && scb.Color != default)
                    {
                        ApplyBackground(handler.PlatformView, scb.Color);
                    }
                    else
                    {
                        if (e.BackgroundColor is Color c && c != default)
                        {
                            ApplyBackground(handler.PlatformView, c);
                            return;
                        }

                        ApplyBackground(handler.PlatformView, Colors.Transparent);
                    }
                }

                static void ApplyBackground(EditText platformView, Color color)
                {
                    platformView.Background = null;
                    //platformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                    platformView.SetBackgroundColor(color.ToPlatform());
                    // platformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Colors.Transparent.ToPlatform());
                    platformView.BackgroundTintList =
                          Android.Content.Res.ColorStateList.ValueOf(color.ToPlatform());
                    // Cache the current padding
                    // return;
                    // var padLeft = platformView.PaddingLeft;
                    // var padTop = platformView.PaddingTop;
                    // var padRight = platformView.PaddingRight;
                    // var padBottom = platformView.PaddingBottom;

                    // platformView.SetPadding(padLeft, padTop / 4, padRight, padBottom / 4);
                }
#endif
            });
        }

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether to remove the border.
        /// </summary>
        /// <value>A bool</value>
        public static bool RemoveBorder
        {
            get;
            set;
        } = false;

        #endregion
    }
}
