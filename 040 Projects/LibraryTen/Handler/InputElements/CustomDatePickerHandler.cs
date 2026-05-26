// <copyright file="CustomDatePickerHandler.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Handler
{
#if ANDROID
    using AndroidX.AppCompat.Widget;
    using Android.Widget;
#elif WINDOWS
    using LibraryTen.Handler;

#endif
    using Microsoft.Maui.Handlers;
    using Microsoft.Maui.Platform;


    /// <summary>
    /// The custom collection view Handler.
    /// </summary>
    [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.17763")]
    [System.Runtime.Versioning.SupportedOSPlatform("android21.0")]
    [System.Runtime.Versioning.SupportedOSPlatform("ios13.0")]
    [System.Runtime.Versioning.SupportedOSPlatform("maccatalyst15.0")]
    public class CustomDatePickerHandler : DatePickerHandler, ICustomInputElementHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomDatePickerHandler"/> class.
        /// </summary>
        public CustomDatePickerHandler()
        {
            Microsoft.Maui.Handlers.DatePickerHandler.Mapper.ReplaceMapping<IDatePicker, Microsoft.Maui.Handlers.IDatePickerHandler>("UpdateBackground", (handler, view) =>
            {
#if WINDOWS
                DatePicker e = (DatePicker)handler.VirtualView;

                if (e != null && RemoveBorder)
                {
                    SetBorder(handler, e);
                }

                static void SetBorder(IDatePickerHandler handler, DatePicker e)
                {
                    if (handler.PlatformView is Microsoft.UI.Xaml.Controls.CalendarDatePicker tb)
                    {
                        tb.BorderThickness = default;
                        tb.CornerRadius = default;
                        tb.BorderBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Colors.Transparent.ToWindowsColor());

                        //tb.BorderThickness = new Microsoft.UI.Xaml.Thickness(4);
                        //tb.CornerRadius = new Microsoft.UI.Xaml.CornerRadius(16);
                        // tb.BorderBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Colors.Lime.ToWindowsColor());
                    }
                }
#endif

#if ANDROID

                Microsoft.Maui.Controls.DatePicker e = (Microsoft.Maui.Controls.DatePicker)handler.VirtualView;
                UpdateBackground(handler, e);
                e.PropertyChanged += (s, args) =>
                {
                    if (args.PropertyName == nameof(e.BackgroundColor)
                        || args.PropertyName == nameof(e.Background))
                    {
                        UpdateBackground(handler, e);
                    }
                };

                return;

                static void UpdateBackground(IDatePickerHandler handler, Microsoft.Maui.Controls.DatePicker e)
                {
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

                static void ApplyBackground(MauiDatePicker platformView, Color color)
                {
                    platformView.BackgroundTintList =
                          Android.Content.Res.ColorStateList.ValueOf(color.ToPlatform());
                    // Cache the current padding
                    var padLeft = platformView.PaddingLeft;
                    var padTop = platformView.PaddingTop;
                    var padRight = platformView.PaddingRight;
                    var padBottom = platformView.PaddingBottom;

                    platformView.SetPadding(padLeft, padTop / 4, padRight, padBottom / 4);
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
